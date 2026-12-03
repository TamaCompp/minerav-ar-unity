using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// MINERAV AR: ketuk koleksi untuk membelahnya menjadi dua, ketuk lagi untuk menutup.
/// Model .glb dari MINERAV sudah terbagi menjadi "Belahan_Kanan" dan "Belahan_Kiri".
/// Skrip ini ditambahkan otomatis oleh KoleksiMarker, tidak perlu dipasang manual.
/// </summary>
public class KoleksiBelah : MonoBehaviour
{
    [Tooltip("Jarak tiap belahan bergeser (dalam ukuran model, 1 = selebar model)")]
    public float jarakGeser = 0.35f;
    [Tooltip("Sudut putar tiap belahan supaya penampang terlihat (derajat)")]
    public float sudutPutar = 50f;
    [Tooltip("Centang kalau belahan berputar ke arah yang salah")]
    public bool balikArahPutar = false;
    public float durasi = 0.6f;

    Transform[] belahan = new Transform[0];
    float[] sisi = new float[0];
    Vector3[] posisiAwal;
    Quaternion[] rotasiAwal;
    float t, target;
    Camera kamera;

    void Start()
    {
        kamera = Camera.main;
        var daftar = new System.Collections.Generic.List<Transform>();
        foreach (var tr in GetComponentsInChildren<Transform>(true))
            if (tr.name.StartsWith("Belahan_")) daftar.Add(tr);
        belahan = daftar.ToArray();

        sisi = new float[belahan.Length];
        posisiAwal = new Vector3[belahan.Length];
        rotasiAwal = new Quaternion[belahan.Length];
        for (int i = 0; i < belahan.Length; i++)
        {
            posisiAwal[i] = belahan[i].localPosition;
            rotasiAwal[i] = belahan[i].localRotation;
            // tentukan sisi kiri/kanan dari letak bendanya (aman meski sumbu glTF dibalik)
            var r = belahan[i].GetComponentsInChildren<Renderer>();
            Vector3 pusat = Vector3.zero;
            foreach (var x in r) pusat += x.bounds.center;
            if (r.Length > 0) pusat /= r.Length;
            float lokalX = transform.InverseTransformPoint(pusat).x;
            sisi[i] = lokalX >= 0 ? 1f : -1f;
        }
        BuatCollider();
    }

    void BuatCollider()
    {
        if (GetComponent<Collider>() != null) return;
        var r = GetComponentsInChildren<Renderer>();
        if (r.Length == 0) return;
        var b = new Bounds(transform.InverseTransformPoint(r[0].bounds.center), Vector3.zero);
        foreach (var x in r)
        {
            b.Encapsulate(transform.InverseTransformPoint(x.bounds.min));
            b.Encapsulate(transform.InverseTransformPoint(x.bounds.max));
        }
        var kotak = gameObject.AddComponent<BoxCollider>();
        kotak.center = b.center;
        kotak.size = b.size;
    }

    void Update()
    {
        if (DiketukPosisi(out Vector2 layar) && kamera != null)
        {
            var sinar = kamera.ScreenPointToRay(layar);
            if (Physics.Raycast(sinar, out RaycastHit kena, 10f) &&
                (kena.transform == transform || kena.transform.IsChildOf(transform)))
            {
                target = target > 0.5f ? 0f : 1f;
            }
        }

        if (Mathf.Approximately(t, target)) return;
        t = Mathf.MoveTowards(t, target, Time.deltaTime / Mathf.Max(0.05f, durasi));
        float halus = t * t * (3f - 2f * t);
        float arah = balikArahPutar ? -1f : 1f;
        for (int i = 0; i < belahan.Length; i++)
        {
            belahan[i].localPosition = posisiAwal[i] + new Vector3(sisi[i] * jarakGeser * halus, 0f, 0f);
            belahan[i].localRotation = rotasiAwal[i] * Quaternion.Euler(0f, arah * sisi[i] * sudutPutar * halus, 0f);
        }
    }

    static bool DiketukPosisi(out Vector2 posisi)
    {
        posisi = Vector2.zero;
#if ENABLE_INPUT_SYSTEM
        var layarSentuh = Touchscreen.current;
        if (layarSentuh != null && layarSentuh.primaryTouch.press.wasPressedThisFrame)
        {
            posisi = layarSentuh.primaryTouch.position.ReadValue();
            return true;
        }
        var tetikus = Mouse.current;
        if (tetikus != null && tetikus.leftButton.wasPressedThisFrame)
        {
            posisi = tetikus.position.ReadValue();
            return true;
        }
        return false;
#else
        if (Input.GetMouseButtonDown(0)) { posisi = Input.mousePosition; return true; }
        return false;
#endif
    }
}
