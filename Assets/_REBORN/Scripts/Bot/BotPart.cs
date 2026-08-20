using UnityEngine;

namespace Reborn
{
    public class BotPart : MonoBehaviour
    {
        public RebornHitPart Part = RebornHitPart.Body;
        public RebornBotController Bot;

        public void ApplyDamage(int amount)
        {
            if (Bot != null)
            {
                Bot.TakeDamage(amount, Part);
            }
        }
    }
}