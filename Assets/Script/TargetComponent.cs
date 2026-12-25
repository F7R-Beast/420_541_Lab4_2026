using UnityEngine;

public class TargetComponent : MonoBehaviour
{
    public Color hitColor = Color.green;
    private Material targetMaterial;
    private Color originalColor;

    private void Awake()
    {
        targetMaterial = GetComponent<Renderer>().material;
        originalColor = targetMaterial.color;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Projectile"))
        {
            return;
        }

        GameManager.Instance.IncrementScore();
        targetMaterial.color = hitColor;
        CancelInvoke(nameof(ResetColor));
        Invoke(nameof(ResetColor), 5f);
    }

    private void ResetColor()
    {
        targetMaterial.color = originalColor;
    }

    private void OnDestroy()
    {
        Destroy(targetMaterial);
    }
}
