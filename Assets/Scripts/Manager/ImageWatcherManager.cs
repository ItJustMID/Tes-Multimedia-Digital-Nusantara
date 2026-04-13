using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using System.Threading.Tasks;

public class ImageWatcherManager : MonoBehaviour
{
    #region  Singleton
    public static ImageWatcherManager instance;

    void Awake()
    {
        instance = this;
    }
    #endregion
    
    public float scanInterval = 3f;

    [SerializeField]
    internal List<Texture2D> fishImage = new List<Texture2D>();
    [SerializeField]
    internal List<Texture2D> trashImage = new List<Texture2D>();

    private string fishFolder;
    private string trashFolder;

    // 🔥 Database utama
    private Dictionary<string, Texture2D> fishImageDatabase = new Dictionary<string, Texture2D>();
    private Dictionary<string, Texture2D> trashImageDatabase = new Dictionary<string, Texture2D>();

    // 🔥 Tracking file yang sedang di-load (anti duplicate)
    private HashSet<string> loadingFiles = new HashSet<string>();

    void Start()
    {
        fishFolder = Path.Combine(Application.persistentDataPath, "Fish");
        trashFolder = Path.Combine(Application.persistentDataPath, "Trash");

        EnsureFolder(fishFolder);
        EnsureFolder(trashFolder);

        Debug.Log("Monitoring Fish: " + fishFolder);
        Debug.Log("Monitoring Trash: " + trashFolder);

        StartCoroutine(ScanRoutine());
    }

    void EnsureFolder(string path)
    {
        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);
    }

    IEnumerator ScanRoutine()
    {
        while (true)
        {
            ScanFolder(fishFolder, fishImageDatabase);
            ScanFolder(trashFolder, trashImageDatabase);

            // 🔥 Sync list setelah update
            SyncList(fishImageDatabase, fishImage);
            SyncList(trashImageDatabase, trashImage);

            yield return new WaitForSeconds(scanInterval);
        }
    }

    void ScanFolder(string folderPath, Dictionary<string, Texture2D> database)
    {
        string[] files = Directory.GetFiles(folderPath, "*.png");
        HashSet<string> currentFiles = new HashSet<string>(files);

        // ➕ ADD FILE BARU
        foreach (string file in currentFiles)
        {
            if (!database.ContainsKey(file) && !loadingFiles.Contains(file))
            {
                loadingFiles.Add(file);
                StartCoroutine(LoadImageAsync(file, database));
            }
        }

        // ❌ REMOVE FILE YANG DIHAPUS
        List<string> toRemove = new List<string>();

        foreach (var entry in database)
        {
            if (!currentFiles.Contains(entry.Key))
            {
                toRemove.Add(entry.Key);
            }
        }

        foreach (string path in toRemove)
        {
            RemoveImage(path, database);
        }
    }

    IEnumerator LoadImageAsync(string path, Dictionary<string, Texture2D> database)
    {
        byte[] fileData = null;
        bool done = false;

        // 🔥 Real async (background thread)
        Task.Run(() =>
        {
            try
            {
                fileData = File.ReadAllBytes(path);
            }
            catch { }
            done = true;
        });

        yield return new WaitUntil(() => done);

        if (fileData == null)
        {
            loadingFiles.Remove(path);
            yield break;
        }

        Texture2D texture = new Texture2D(2, 2);
        texture.LoadImage(fileData);

        database[path] = texture;

        loadingFiles.Remove(path);

        Debug.Log("Loaded: " + path);
    }

    void RemoveImage(string path, Dictionary<string, Texture2D> database)
    {
        if (database.TryGetValue(path, out Texture2D tex))
        {
            Destroy(tex);
            database.Remove(path);

            Debug.Log("Removed: " + path);
        }
    }

    void SyncList(Dictionary<string, Texture2D> database, List<Texture2D> list)
    {
        list.Clear();
        list.AddRange(database.Values);
    }
}