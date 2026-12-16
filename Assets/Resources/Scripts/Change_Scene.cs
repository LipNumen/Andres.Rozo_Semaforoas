using UnityEngine;
using UnityEngine.SceneManagement;
public class Change_Scene : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void IrGameplay()
    {
        SceneManager.LoadScene("Gameplay");
    }
}
