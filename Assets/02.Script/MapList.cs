using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MapList : MonoBehaviour
{
    [SerializeField] private MapData[] mapDatas;
    [SerializeField] private RectTransform content;
    [SerializeField] private GameObject itemTemplate;
    [SerializeField] private string gameSceneName = "Main";

    private void Start()
    {
        Populate();
    }

    private void Populate()
    {
        // 템플릿(자식 0번)을 제외한 기존 항목 제거
        for (int i = content.childCount - 1; i >= 0; i--)
        {
            var child = content.GetChild(i).gameObject;
            if (child != itemTemplate)
                Destroy(child);
        }

        itemTemplate.SetActive(false);

        foreach (var map in mapDatas)
        {
            if (map == null) continue;

            var item = Instantiate(itemTemplate, content);
            item.SetActive(true);
            item.GetComponentInChildren<TMP_Text>().text = map.name;
            item.GetComponentInChildren<MapPreview>().SetMap(map);

            var selected = map;
            item.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(() =>
            {
                WorldController.Data = selected;
                SceneManager.LoadScene(gameSceneName);
            });
        }
    }
}
