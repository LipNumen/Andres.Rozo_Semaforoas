using UnityEngine;
using UnityEngine.SceneManagement;
public class MenuManagers : MonoBehaviour
{
    //Bloque de Vaiables
    public GameObject panel;
    public bool esta_encendido;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Apago el panel
        panel.SetActive(false);
    }
    // funcion para encender o apagar el panel
    public void ControlPanel()
    {
        //condicion, == es comparacion
        if(esta_encendido == false)
        {
            //Accion = Significa Asignacion
            esta_encendido = true;
            //enciende el panel
            panel.SetActive(true);
            //Lanco un mensaje
            Debug.Log("He abierto el panel");
        }
        else
        {
            //Accion = Significa Asignacion
            esta_encendido = false;
            //enciende el panel
            panel.SetActive(false);
            //Lanco un mensaje
            Debug.Log("He cerrado el panel");
        }
    }
}