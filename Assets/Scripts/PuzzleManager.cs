using UnityEngine;
using TMPro;

public class PuzzleManager : MonoBehaviour
{
    [Header("Piezas del puzzle")]
    public GameObject[] pieces;
    public GameObject targetCube;

    [Header("UI")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI statusText;
    public GameObject winPanel;

    [Header("Configuración de posiciones")]
    // Dónde aparecen las piezas al inicio (dispersas)
    public Vector3[] startPositions = new Vector3[]
    {
        new Vector3(-0.4f,  0.1f, 1.2f),
        new Vector3( 0.4f,  0.1f, 1.2f),
        new Vector3(-0.4f, -0.2f, 1.4f),
        new Vector3( 0.4f, -0.2f, 1.4f),
    };

    // Dónde deben quedar (forman el cubo completo)
    public Vector3[] solvedPositions = new Vector3[]
    {
        new Vector3(-0.125f,  0.125f, 1.5f),
        new Vector3( 0.125f,  0.125f, 1.5f),
        new Vector3(-0.125f, -0.125f, 1.5f),
        new Vector3( 0.125f, -0.125f, 1.5f),
    };

    private float startTime;
    private bool gameWon = false;

    void Start()
    {
        startTime = Time.time;
        winPanel.SetActive(false);
        IniciarPuzzle();
    }

    void Update()
    {
        if (!gameWon)
        {
            float elapsed = Time.time - startTime;
            int minutos = (int)(elapsed / 60);
            int segundos = (int)(elapsed % 60);
            timerText.text = $"⏱ {minutos:00}:{segundos:00}";
        }
    }

void IniciarPuzzle()
{
    // Posiciona las piezas relativas a la posición inicial de la cámara
    // no relativas a ella en cada frame
    Vector3 cameraForward = Camera.main.transform.forward;
    Vector3 cameraPos = Camera.main.transform.position;
    
    // Punto de referencia fijo en el mundo real
    Vector3 anchor = cameraPos + cameraForward * 1.5f;

    for (int i = 0; i < pieces.Length; i++)
    {
        pieces[i].transform.position = anchor + startPositions[i];

        DraggablePiece dp = pieces[i].GetComponent<DraggablePiece>();
        if (dp != null)
        {
            dp.isPlaced = false;
            dp.targetPosition = anchor + solvedPositions[i];
        }
    }

    // Ancla el TargetCube también
    if (targetCube != null)
        targetCube.transform.position = anchor;
}

    public void CheckWin()
    {
        foreach (GameObject piece in pieces)
        {
            DraggablePiece dp = piece.GetComponent<DraggablePiece>();
            if (dp == null || !dp.isPlaced) return;
        }

        // ¡Ganó!
        gameWon = true;
        float tiempoFinal = Time.time - startTime;
        winPanel.SetActive(true);
        statusText.text = $"¡Completado en {tiempoFinal:F1} segundos!";
    }

    public void Reiniciar()
    {
        gameWon = false;
        winPanel.SetActive(false);
        startTime = Time.time;

        // Restaura los colores originales de cada pieza
        Color[] coloresOriginales = { Color.red, Color.blue, Color.yellow, Color.green };
        for (int i = 0; i < pieces.Length; i++)
        {
            pieces[i].GetComponent<Renderer>().material.color = coloresOriginales[i];
        }

        IniciarPuzzle();
    }
}