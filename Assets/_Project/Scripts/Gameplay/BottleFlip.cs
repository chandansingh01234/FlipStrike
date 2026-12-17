using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace FlipStrike
{
    /// <summary>
    /// MOUSE SIMULATION ONLY. In the real arcade a physical bottle lands on the screen, so nothing is drawn.
    /// Here a click throws a drawn bottle: it falls end-over-end toward the click (bigger = higher, seen from
    /// above, with its shadow growing underneath), lands upright on a hit or tips over and slides on a miss,
    /// then fades out so the target stays clear. Press B to switch it off (instant hits, like the real game).
    /// </summary>
    public class BottleFlip : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer[] bottles;
        [SerializeField] private SpriteRenderer[] shadows;
        [SerializeField] private TargetMover target;
        [SerializeField] private float flightTime = 0.26f;
        [SerializeField] private float dropHeight = 2.2f;
        [SerializeField] private float airScale = 1.55f;
        [SerializeField] private float bottleHeight = 1.35f;

        public bool Enabled { get; set; } = true;

        private int next;
        private readonly List<Follower> riding = new List<Follower>();

        private class Follower { public Transform bottle, shadow; public Vector2 offset; }

        /// <summary>Throw a bottle at <paramref name="click"/>. <paramref name="onLand"/> gets the landing point.</summary>
        public void Throw(Vector2 click, bool hit, Action<Vector2> onLand)
        {
            int i = next;
            next = (next + 1) % bottles.Length;
            var b = bottles[i];
            var s = shadows[i];
            var bt = b.transform;
            var st = s.transform;
            ReleaseFollower(bt);
            bt.DOKill(); b.DOKill(); st.DOKill(); s.DOKill();

            // On a hit the bottle homes onto the moving target, so it always lands where it was judged.
            Vector2 offset = hit ? Vector2.ClampMagnitude(click - target.Position, target.Radius * 0.55f) : Vector2.zero;
            Func<Vector2> land = hit ? () => target.Position + offset : () => click;
            float spinEnd = hit ? -720f : -720f + 90f * (click.x < 0 ? -1f : 1f);

            b.gameObject.SetActive(true);
            s.gameObject.SetActive(true);
            b.color = Color.white;
            s.color = new Color(s.color.r, s.color.g, s.color.b, 0f);
            bt.localRotation = Quaternion.Euler(0, 0, -40f);

            float progress = 0f;
            DOTween.To(() => progress, v =>
                {
                    progress = v;
                    Vector2 l = land();
                    // fall: from above (+y, bigger) to the landing point, accelerating like gravity
                    float fall = v * v;
                    float h = 1f - fall;
                    float upright = hit ? bottleHeight * 0.5f * Mathf.Clamp01(v * 1.2f) : 0f;
                    bt.position = new Vector3(l.x, l.y + dropHeight * h + upright, 0);
                    bt.localScale = Vector3.one * Mathf.Lerp(airScale, 1f, fall);
                    bt.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(-40f, spinEnd, 1f - (1f - v) * (1f - v)));
                    st.position = new Vector3(l.x + 0.12f * h, l.y - 0.05f, 0);
                    st.localScale = new Vector3(Mathf.Lerp(0.35f, 0.85f, fall), Mathf.Lerp(0.14f, 0.3f, fall), 1);
                    s.color = new Color(s.color.r, s.color.g, s.color.b, Mathf.Lerp(0.1f, 0.5f, fall));
                }, 1f, flightTime)
                .SetEase(Ease.Linear) // the curve above shapes the motion (gravity-style fall, decelerating spin)
                .SetLink(b.gameObject)
                .OnComplete(() =>
                {
                    Vector2 l = land();
                    onLand?.Invoke(l);
                    if (hit) LandUpright(bt, b, st, s, offset);
                    else TipOver(bt, b, st, s, l, click);
                });
        }

        private void LandUpright(Transform bt, SpriteRenderer b, Transform st, SpriteRenderer s, Vector2 offset)
        {
            riding.Add(new Follower { bottle = bt, shadow = st, offset = offset });
            bt.localRotation = Quaternion.identity;
            // impact squash, then settle with overshoot
            DOTween.Sequence().SetLink(b.gameObject)
                .Append(bt.DOScale(new Vector3(1.2f, 0.8f, 1f), 0.06f).SetEase(Ease.OutQuad))
                .Append(bt.DOScale(Vector3.one, 0.28f).SetEase(Ease.OutBack, 2.5f))
                .AppendInterval(0.35f)
                .Append(b.DOFade(0f, 0.22f).SetEase(Ease.InQuad))
                .Join(s.DOFade(0f, 0.22f))
                .Join(bt.DOScale(0.85f, 0.22f).SetEase(Ease.InCubic))
                .OnComplete(() => Hide(bt, b, st, s));
        }

        private void TipOver(Transform bt, SpriteRenderer b, Transform st, SpriteRenderer s, Vector2 l, Vector2 click)
        {
            // lands on its side and skids a little across the water, then sinks away
            float dir = click.x < 0 ? -1f : 1f;
            Vector3 slide = new Vector3(dir * 0.45f, -0.08f, 0);
            DOTween.Sequence().SetLink(b.gameObject)
                .Append(bt.DOMove(bt.position + slide, 0.36f).SetEase(Ease.OutCubic))
                .Join(bt.DORotate(new Vector3(0, 0, bt.eulerAngles.z + dir * -28f), 0.36f).SetEase(Ease.OutCubic))
                .Join(st.DOMove(st.position + slide, 0.36f).SetEase(Ease.OutCubic))
                .Append(b.DOFade(0f, 0.2f).SetEase(Ease.InQuad))
                .Join(s.DOFade(0f, 0.2f))
                .OnComplete(() => Hide(bt, b, st, s));
        }

        private void Hide(Transform bt, SpriteRenderer b, Transform st, SpriteRenderer s)
        {
            ReleaseFollower(bt);
            b.gameObject.SetActive(false);
            s.gameObject.SetActive(false);
        }

        private void ReleaseFollower(Transform bt) => riding.RemoveAll(f => f.bottle == bt);

        /// <summary>Clear everything (level start / replay).</summary>
        public void ResetAll()
        {
            riding.Clear();
            for (int i = 0; i < bottles.Length; i++)
            {
                bottles[i].transform.DOKill(); bottles[i].DOKill();
                shadows[i].transform.DOKill(); shadows[i].DOKill();
                bottles[i].gameObject.SetActive(false);
                shadows[i].gameObject.SetActive(false);
            }
        }

        private void LateUpdate()
        {
            // landed bottles ride on the drifting target until they fade
            foreach (var f in riding)
            {
                Vector2 l = target.Position + f.offset;
                f.bottle.position = new Vector3(l.x, l.y + bottleHeight * 0.5f * f.bottle.localScale.y, 0);
                f.shadow.position = new Vector3(l.x + 0.08f, l.y - 0.05f, 0);
            }
        }
    }
}
