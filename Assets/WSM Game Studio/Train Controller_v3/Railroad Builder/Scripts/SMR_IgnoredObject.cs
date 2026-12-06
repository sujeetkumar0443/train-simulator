using UnityEngine;

namespace WSMGameStudio.Splines
{
    public class SMR_IgnoredObject : MonoBehaviour
    {
      
     
        private void OnTriggerEnter(Collider other)
        {
            if (MainMenu.level == 0)
            {
                if (other.CompareTag("Train"))
                {
                    gameObject.SetActive(false);
                }
            }
        }
    }
}
