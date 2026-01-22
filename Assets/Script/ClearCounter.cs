using UnityEngine;

public class ClearCounter : MonoBehaviour
{
    public void Interagir()
    {
        Debug.Log("INTERAÇÃO COM BALCÃO FUNCIONOU!");
        GetComponent<Renderer>().material.color = Color.green;
    }
}
