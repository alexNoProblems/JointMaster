using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(HingeJoint))]
public class SwingImpulse : MonoBehaviour
{
   private const KeyCode ImpulseKey = KeyCode.Space;
   
   [SerializeField] private float _impulse = 3f;

   private Rigidbody _seatRigidbody;
   private HingeJoint _joint;
   private void Awake()
   {
      _seatRigidbody = GetComponent<Rigidbody>();
      _joint = GetComponent<HingeJoint>();
   }

   private void Update()
   {
      if (Input.GetKeyDown(ImpulseKey))
      {
         Vector3 worldAxis = transform.TransformDirection(_joint.axis);
         _seatRigidbody.AddTorque(worldAxis * _impulse, ForceMode.Impulse);
      }
   }
}
