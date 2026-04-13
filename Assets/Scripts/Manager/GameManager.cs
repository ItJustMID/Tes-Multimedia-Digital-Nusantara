using com.cyborgAssets.inspectorButtonPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    #region Singleton
    public static GameManager instance;

    void Awake()
    {
        instance = this;
    }
    #endregion

    [SerializeField]
    private RawImage baseImage;
    [SerializeField]
    private Transform parentImage;

    private ImageWatcherManager assetImage;

    void Start()
    {
        assetImage = ImageWatcherManager.instance;

    }

    [ProButton]
    internal void SpawnFish()
    {
        for (int i = 0; i < assetImage.fishImage.Count; i++)
        {
            Vector2 position = new Vector2(Random.Range(0, 10), Random.Range(0, 10));
            RawImage _baseImage = Instantiate(baseImage, position, Quaternion.identity, parentImage);
            _baseImage.texture = assetImage.fishImage[i];
            _baseImage.GetComponent<RectTransform>().localScale = new Vector3(1, 1, 1);
        }
    }
}