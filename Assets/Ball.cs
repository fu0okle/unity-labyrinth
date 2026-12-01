using UnityEngine;

public class Ball : MonoBehaviour
{
    private Vector3 initialLocalPos;
    private Rigidbody rb;
    private AudioSource audioSource;

    void Awake()
    {
        // Запоминаем исходные координаты шарика внутри ImageTarget
        initialLocalPos = transform.localPosition;
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        ResetBall();
    }

    public void ResetBall()
    {
        // Возвращаем на старт и сбрасываем накопленные скорости
        transform.localPosition = initialLocalPos;
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    void Update()
    {
        // Если шарик провалился ниже пола (-0.3) или улетел слишком далеко — возвращаем на старт
        if (transform.localPosition.y < -0.3f || transform.localPosition.magnitude > 3f)
        {
            ResetBall();
        }

        // Логика звука качения (проверка движения по горизонтали)
        if (rb != null && audioSource != null)
        {
            Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            if (horizontalVelocity.magnitude > 0.05f && !audioSource.isPlaying)
            {
                audioSource.Play();
            }
            else if (horizontalVelocity.magnitude <= 0.05f && audioSource.isPlaying)
            {
                audioSource.Pause();
            }
        }
    }
}