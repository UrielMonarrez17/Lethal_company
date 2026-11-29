using UnityEngine;

/// <summary>
/// Interactive world pickup dropped when the Nutcracker is defeated.
/// Press E near it to equip the double-barrel shotgun.
/// </summary>
public class ShotgunPickup : MonoBehaviour
{
    public int loadedShells = 2;
    public int extraShells = 4;
    public float spinSpeed = 35f;

    private Vector3 startPos;

    private void Start()
    {
        startPos = transform.position;
        if (GetComponentInChildren<Collider>() == null)
        {
            BoxCollider col = gameObject.AddComponent<BoxCollider>();
            col.size = new Vector3(0.4f, 0.3f, 1.0f);
            col.isTrigger = true;
        }
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
        transform.position = startPos + Vector3.up * (Mathf.Sin(Time.time * 2.2f) * 0.06f);
    }
}
