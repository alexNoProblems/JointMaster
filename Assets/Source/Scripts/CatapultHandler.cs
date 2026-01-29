using UnityEngine;

[RequireComponent(typeof(SpringJoint))]
public class CatapultHandler : MonoBehaviour
{
    private const KeyCode LaunchKey = KeyCode.L;
    private const KeyCode ResetKey = KeyCode.R;

    [SerializeField] private Transform _downPoint;
    [SerializeField] private Transform _upPoint;
    [SerializeField] private Rigidbody _spoonRigidbody;
    [SerializeField] private Rigidbody _projectilePrefab;
    [SerializeField] private Transform _spawnPoint;

    [SerializeField] private float _launchSpring = 800f;
    [SerializeField] private float _resetSpring = 300f;

    private SpringJoint _joint;
    private Rigidbody _currentProjectile;

    private void Awake()
    {
        _joint = GetComponent<SpringJoint>();

        if (_spoonRigidbody == null)
            _spoonRigidbody = GetComponent<Rigidbody>();

        _joint.connectedBody = null;
        _joint.autoConfigureConnectedAnchor = false;

        SpawnProjectile();
        SetDownState();
    }

    private void Update()
    {
        if (Input.GetKeyDown(LaunchKey))
            Launch();

        if (Input.GetKeyDown(ResetKey))
            ResetCatapult();
    }

    private void Launch()
    {
        _joint.connectedAnchor = _upPoint.position;
        _joint.spring = _launchSpring;
    }

    private void ResetCatapult()
    {
        SetDownState();
        
        _spoonRigidbody.velocity = Vector3.zero;
        _spoonRigidbody.angularVelocity = Vector3.zero;
        
        SpawnProjectile();
    }

    private void SetDownState()
    {
        _joint.connectedAnchor = _downPoint.position;
        _joint.spring = _resetSpring;
    }

    private void SpawnProjectile()
    {
        if (_projectilePrefab == null || _spawnPoint == null)
            return;
        
        _currentProjectile = Instantiate(_projectilePrefab, _spawnPoint.position, Quaternion.identity);
        _currentProjectile.velocity = Vector3.zero;
        _currentProjectile.angularVelocity = Vector3.zero;
    }
}
