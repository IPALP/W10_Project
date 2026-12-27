using UnityEngine;
public class Dock : MonoBehaviour
{
    private enum DockType {PickUp, DropOff}
    [SerializeField] private DockType type;
    [SerializeField] private GameObject crateOnBoard;
    [SerializeField] private GameObject prompt;

    private bool boatInRange;

    private void Update()
    {
        if(!boatInRange || !CanUse()) return;

        if(Input.GetKeyDown(KeyCode.E))
        {
            Use();
        }
    }

    private bool CanUse()
    {
        bool hasCargo = GameManager.Instance.HasCargo;
        return type == DockType.PickUp ? !hasCargo : hasCargo;
    }
    private void Use()
    {
        if(type == DockType.PickUp)
        {
            GameManager.Instance.PickUpCargo();
            crateOnBoard.SetActive(true);
        }
        else
        {
            GameManager.Instance.DeliveryCargo();
            crateOnBoard.SetActive(false);
        }
        prompt.SetActive(false);
    }
    private void OnTriggerEnter(Collider other)
    {
         if(!other.CompareTag("Player")) return;
        boatInRange = true;
        prompt.SetActive(CanUse()); 
    }
    private void OnTriggerExit(Collider other)
    {
        if(!other.CompareTag("Player")) return;
        boatInRange = false;
        prompt.SetActive(false);
    }
}