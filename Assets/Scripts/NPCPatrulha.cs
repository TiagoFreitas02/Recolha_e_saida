using System.Collections; 
using UnityEngine;

public class NPCPatrulha : MonoBehaviour
{
    [SerializeField] Transform pontoA;
    [SerializeField] Transform pontoB;
    [SerializeField] float velocidade = 2.5f;
    [SerializeField] float tempoPausa = 3.0f;

    void Start()
    {
        if (pontoA != null && pontoB != null)
        {
            StartCoroutine(RotinaPatrulhaCoroutine());
        }
    }

    IEnumerator RotinaPatrulhaCoroutine()
    {
        Transform destinoAtual = pontoA;

        while (true)
        {
            while (Vector3.Distance(transform.position, destinoAtual.position) > 0.1f)
            {
                Vector3 alvoNivelado = new Vector3(destinoAtual.position.x, transform.position.y, destinoAtual.position.z);

                transform.LookAt(alvoNivelado);

                transform.position = Vector3.MoveTowards(transform.position, alvoNivelado, velocidade * Time.deltaTime);

                yield return null;
            }

            yield return new WaitForSeconds(tempoPausa);

            if (destinoAtual == pontoA)
            {
                destinoAtual = pontoB;
            }
            else
            {
                destinoAtual = pontoA;
            }
        }
    }
}