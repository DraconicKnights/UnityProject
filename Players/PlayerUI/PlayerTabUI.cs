using TMPro;
using UnityEngine;

namespace Players.PlayerUI
{
    public class PlayerTabUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text playerNameText;
        [SerializeField] private TMP_Text playerBadgeText;
        
        public void SetListData(string playerName, string playerBadge)
        {
            playerNameText.text = playerName;
            playerBadgeText.text = playerBadge;
        }
        
    }
}