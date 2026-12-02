using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[RequireComponent(typeof(PointEffector2D))]
public class exsplosion : MonoBehaviour
{
    [SerializeField] private Button btn;
    [SerializeField] private float explosionForce = 500f;
    private PointEffector2D _effector;

    private void Awake()
    {
        _effector = GetComponent<PointEffector2D>();
        _effector.forceMagnitude = 0f;
        btn.onClick.AddListener(() => StartCoroutine(ExplodeRoutine()));
    }

    private IEnumerator ExplodeRoutine()
    {
        _effector.forceMagnitude = explosionForce;
        yield return new WaitForSeconds(0.1f);
        _effector.forceMagnitude = 0f;
    }
}

