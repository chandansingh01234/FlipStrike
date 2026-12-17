using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace FlipStrike
{
    /// <summary>Row of flip slots built from the level's flipsNeeded, plus the big "1 / 2" count.</summary>
    public class FlipSlots : MonoBehaviour
    {
        [SerializeField] private FlipSlot slotPrefab;
        [SerializeField] private RectTransform container;
        [SerializeField] private TMP_Text countText;

        private readonly List<FlipSlot> slots = new List<FlipSlot>();
        private int needed;

        public void Build(int flipsNeeded)
        {
            needed = flipsNeeded;
            if (slots.Count != flipsNeeded)
            {
                foreach (var s in slots) if (s != null) Destroy(s.gameObject);
                slots.Clear();
                for (int i = 0; i < flipsNeeded; i++)
                {
                    var slot = Instantiate(slotPrefab, container);
                    slot.name = $"FlipSlot_{i + 1}";
                    slots.Add(slot);
                }
            }
            foreach (var s in slots) s.SetEmpty();
            SetCount(0, animate: false);
        }

        public void Fill(int flipsDone)
        {
            for (int i = 0; i < slots.Count; i++)
                if (i < flipsDone && !slots[i].IsFilled) slots[i].SetFilled(animate: true);
            SetCount(flipsDone, animate: true);
        }

        private void SetCount(int done, bool animate)
        {
            countText.text = $"{done}<size=70%><color=#FFFFFF99>/{needed}</color></size>";
            if (animate) UIAnim.Punch(countText.transform, 0.25f, 0.4f);
        }
    }
}
