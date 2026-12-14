using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EnemyLossDisplay : MonoBehaviour
{
    [SerializeField] TMP_Text enemyLossInfo;

    public void SetMixedLosses(string report)=>enemyLossInfo.text=report;

    public void SetLossesInfo(int AssaultType, int casualities) 
    {
        switch (AssaultType) 
        {
            case 0:
                enemyLossInfo.text = "Azab infantry:<br>";
                break;

            case 1:
                enemyLossInfo.text = "Gönüllü irregulars:<br>";
                break;

            case 3:
                enemyLossInfo.text = "Sipahi cavalry:<br>";
                break;
            case 2:
                enemyLossInfo.text = "Janissary Warriors:<br>";
                break;
        }

        enemyLossInfo.text += casualities.ToString();
    }
}
