using UnityEngine;

public class DefeatableEnemy : MonoBehaviour
{
    public System.Action OnDefeated;
    [SerializeField] public bool defeated = false;

        public void SetDefeated()
    {
        if (defeated) return;
        defeated = true;
        OnDefeated?.Invoke();
    }
}
