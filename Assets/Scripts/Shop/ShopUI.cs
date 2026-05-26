using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopUI : MonoBehaviour
{
    public TMP_Text coinsText;

    public ShopTerminal terminal;            // ShopTerminal
    public Transform listRoot;               // VerticalLayoutGroup
    public GameObject itemButtonPrefab;      // Button prefab

    void OnEnable()
    {
        PlayerInventory.OnCoinsChanged += UpdateCoins;
        UpdateCoins(PlayerInventory.CurrentCoins);
        RenderProducts();
    }

    void OnDisable()
    {
        PlayerInventory.OnCoinsChanged -= UpdateCoins;
    }

    void UpdateCoins(int coins)
    {
        if (coinsText != null) coinsText.text = coins.ToString();
    }

    void RenderProducts()
    {
        if (terminal == null || terminal.products == null || listRoot == null || itemButtonPrefab == null) return;

        for (int i = listRoot.childCount - 1; i >= 0; i--)
            GameObject.Destroy(listRoot.GetChild(i).gameObject);

        for (int i = 0; i < terminal.products.Length; i++)
        {
            var p = terminal.products[i];
            var go = GameObject.Instantiate(itemButtonPrefab, listRoot);

            var texts = go.GetComponentsInChildren<TMP_Text>(true);
            for (int t = 0; t < texts.Length; t++)
            {
                if (texts[t].name.Contains("Name")) texts[t].text = p.displayName;
                else if (texts[t].name.Contains("Price")) texts[t].text = p.cost.ToString();
            }

            var btn = go.GetComponentInChildren<Button>(true);
            int captured = i;
            btn.onClick.AddListener(() => terminal.PurchaseByIndex(captured));
        }
    }
}

