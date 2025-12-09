using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI score;
    [SerializeField] private TextMeshProUGUI coin;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (score != null || coin != null)
        {
            score.text = GamePlayManager.Instance.score.ToString();
            coin.text = GamePlayManager.Instance.coinInMatch.ToString();
        }
    }
}
