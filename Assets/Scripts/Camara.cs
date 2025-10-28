using UnityEngine;

public class Camara : MonoBehaviour
{
    public Transform jugador;

    // Update is called once per frame
    private void LateUpdate()
    {
        this.transform.position = new Vector3(jugador.position.x+0.1f, jugador.position.y, -1);
    }
}
