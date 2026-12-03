using TMPro;
using UnityEngine;

public class TowerOptionButton : MonoBehaviour
{
    public int towerIndex;
    public TowerSpot parentSpot;
    public SpriteRenderer iconRenderer;
    public TMP_Text txtPrice;

    private void Start()
    {
        if (iconRenderer == null)
        {
            iconRenderer = GetComponent<SpriteRenderer>();
        }

        UpdateButtonVisual();
    }

    private void UpdateButtonVisual()
    {
        if (parentSpot == null || parentSpot.towerPrefabs == null) return;
        if (towerIndex < 0 || towerIndex >= parentSpot.towerPrefabs.Length) return;

        Tower tower = parentSpot.towerPrefabs[towerIndex].GetComponent<Tower>();
        if (tower == null) return;

        if (iconRenderer != null && tower.towerIcon != null)
        {
            iconRenderer.sprite = tower.towerIcon;
        }

        if (txtPrice != null)
        {
            txtPrice.text = tower.cost.ToString();
        }
    }

    public void SelectThisTower()
    {
        parentSpot.BuildTower(towerIndex);
    }
}
