using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// MINERAV AR: memunculkan model koleksi museum di atas kartu marker.
// Satu kartu = satu koleksi. Urutan "Nama Gambar" harus sama dengan urutan "Model".
public class KoleksiMarker : MonoBehaviour
{
    public ARTrackedImageManager pengelolaGambar;

    public string[] namaGambar = { "marker-kuarsa", "marker-zamrud", "marker-biotite", "marker-homoerectus", "marker-gajah" };

    public GameObject[] model = new GameObject[5];

    public float ukuran = 0.12f;

    readonly Dictionary<TrackableId, GameObject> modelAktif = new Dictionary<TrackableId, GameObject>();

    void Awake()
    {
        if (pengelolaGambar == null) pengelolaGambar = GetComponent<ARTrackedImageManager>();
    }

    void OnEnable() { pengelolaGambar.trackablesChanged.AddListener(SaatBerubah); }
    void OnDisable() { pengelolaGambar.trackablesChanged.RemoveListener(SaatBerubah); }

    void SaatBerubah(ARTrackablesChangedEventArgs<ARTrackedImage> e)
    {
        foreach (var gambar in e.added) Munculkan(gambar);
        foreach (var gambar in e.updated) Perbarui(gambar);
        foreach (var pasangan in e.removed)
        {
            if (modelAktif.TryGetValue(pasangan.Key, out var obj))
            {
                Destroy(obj);
                modelAktif.Remove(pasangan.Key);
            }
        }
    }

    GameObject CariModel(string nama)
    {
        for (int i = 0; i < namaGambar.Length && i < model.Length; i++)
            if (namaGambar[i] == nama) return model[i];
        return null;
    }

    void Munculkan(ARTrackedImage gambar)
    {
        var nama = gambar.referenceImage.name;
        var asli = CariModel(nama);
        if (asli == null)
        {
            Debug.LogWarning("[MINERAV] Tidak ada model untuk kartu: " + nama);
            return;
        }

        var obj = Instantiate(asli, gambar.transform);
        obj.name = "Koleksi_" + nama;
        obj.transform.localRotation = Quaternion.identity;
        obj.transform.localScale = Vector3.one * ukuran;
        obj.transform.localPosition = new Vector3(0f, ukuran * 0.5f, 0f);

        if (obj.GetComponent<KoleksiBelah>() == null) obj.AddComponent<KoleksiBelah>();
        modelAktif[gambar.trackableId] = obj;
    }

    void Perbarui(ARTrackedImage gambar)
    {
        if (!modelAktif.TryGetValue(gambar.trackableId, out var obj))
        {
            Munculkan(gambar);
            return;
        }
        obj.SetActive(gambar.trackingState == TrackingState.Tracking);
    }
}