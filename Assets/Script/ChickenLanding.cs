using UnityEngine;

public class ChickenLanding : MonoBehaviour
{
    private Rigidbody rb;
    private Quaternion startRotation;
    private bool hasLanded = false;

    // Vitesse en dessous de laquelle on considère que le poulet a atterri
    public float landingThreshold = 0.3f;

    // Petit délai avant de vérifier l'atterrissage (pour ne pas détecter le début)
    private float timer = 0f;
    private float checkDelay = 0.5f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        startRotation = Quaternion.identity;
    }

    public void SetStartRotation(Quaternion rotation)
    {
        startRotation = rotation;
    }

    void Update()
    {
        if (hasLanded) return;

        timer += Time.deltaTime;
        if (timer < checkDelay) return;

        // On vérifie si le poulet a presque arrêté de bouger
        if (rb != null && rb.linearVelocity.magnitude < landingThreshold)
        {
            hasLanded = true;

            // On remet la rotation d'origine
            transform.rotation = startRotation;

            // On arrête toute physique résiduelle
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            // On relance l'animation
            Animator animator = GetComponent<Animator>();
            if (animator != null)
            {
                animator.Rebind();
                animator.Update(0f);
            }
        }
    }
}
