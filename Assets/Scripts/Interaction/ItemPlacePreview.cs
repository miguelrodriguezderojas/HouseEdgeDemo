using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class ItemPlacePreview : MonoBehaviour
{
    [SerializeField]
    private GameObject previewPrefab;

    [SerializeField]
    private LayerMask previewPlaceMask;

    [SerializeField]
    private float placeRange = 2f;

    private bool previewPlaced = false;

    private void Awake()
    {
        CreatePreview();
    }

    private void Update()
    {
        TryPlacePreview();
    }

    private void OnDisable()
    {
        UnplacePreview();
    }

    private void CreatePreview()
    {
        previewPrefab = Instantiate(previewPrefab);
        previewPrefab.transform.SetParent(transform, false);
        previewPrefab.transform.localPosition = Vector3.zero;
        previewPrefab.transform.localRotation = Quaternion.identity;
        previewPrefab.transform.localScale = Vector3.one;
        previewPrefab.SetActive(false);
    }

    private void TryPlacePreview()
    {
        Ray ray = new(Camera.main.transform.position, Camera.main.transform.forward);

        bool placeFound = Physics.Raycast(ray, out RaycastHit hit, placeRange, previewPlaceMask);

        if (placeFound)
        {
            PlacePreview(hit);
        }
        else
        {
            UnplacePreview();
        }
    }

    private void PlacePreview(RaycastHit hit)
    {
        previewPrefab.transform.SetParent(null);
        previewPrefab.transform.position = hit.point;
        previewPrefab.transform.rotation = Quaternion.identity;
        previewPrefab.transform.forward = -hit.normal;
        previewPrefab.transform.localScale = Vector3.one;
        previewPrefab.SetActive(true);
        previewPlaced = true;
    }

    private void UnplacePreview()
    {
        if (!previewPlaced)
            return;

        previewPrefab.transform.SetParent(transform);
        previewPrefab.transform.localPosition = Vector3.zero;
        previewPrefab.transform.localRotation = Quaternion.identity;
        previewPrefab.transform.localScale = Vector3.one;
        previewPrefab.SetActive(false);
        previewPlaced = false;
    }
}
