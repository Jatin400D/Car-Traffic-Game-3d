using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class carController : MonoBehaviour
{
   public enum Cartype
    {
        FrontwheeldRIVE,
        RearWheelDrive,
        FourWheelDrive
    }

    public Cartype cartype = Cartype.FourWheelDrive;
    public enum ControllMode
    {
        keyboard,
        button
    };

    public ControllMode controllMode;

   [ SerializeField] private float maxFuel = 100f;   
    [SerializeField] private float currentFuel;      
    [SerializeField] private float fuelConsumptionRate = 5f;


    [SerializeField] private GameObject FrontWheeleft;
    [SerializeField] private GameObject FrontWheeright;
    [SerializeField] private GameObject RearWheelLeft;
    [SerializeField] private GameObject RearWheelRight;


    [SerializeField] private Slider DistanceBar;
    [SerializeField] private float Target = 1500f;
    private float startZ;
    private float displayedProgress = 0f;
    private float realProgress = 0f;

    //collider
    [SerializeField] private WheelCollider frontwheelleftcollider;
    [SerializeField]private WheelCollider frontwheelrightcollider;
    [SerializeField]private WheelCollider backwheelleftcollider;
    [SerializeField]private WheelCollider BackwheelRightcollider;



    //movement
    private float currentspeed;
    [SerializeField] float maximumtorq;
    [SerializeField] float minimumsteerAngle = 20f;
    [SerializeField] float maximumspeed;
    [SerializeField] float brakepower;
    [SerializeField] Transform com;
    [SerializeField] float carspeed;
    [SerializeField] float carspeedConverted;
    [SerializeField] float motorTprque;
    [SerializeField] float tireAngle;
    [SerializeField] float vertical = 0f;
    [SerializeField] float horizontal = 0f;

    [SerializeField] UiManager UiManager;




    bool Handbrake = false;
    public int Maxlaps;
    public int Currentlap;
    Rigidbody carrigidbody;
    public AudioSource EngineSound;
    public AudioClip Engineclip;
    public AudioClip Crash;


    private void CalculateDistance()
    {
        float traveled = transform.position.z - startZ;

        // normalized progress (0 → 1)
        realProgress = Mathf.Clamp01(traveled / Target);

         displayedProgress = Mathf.Lerp(displayedProgress, realProgress, Time.deltaTime * 10f);

       
         DistanceBar.value = displayedProgress;

        // win condition
        if (traveled >= Target)
        {
            UiManager.Gamewin();
        }
           
    }


  


    private void Start()
    {
        carrigidbody = GetComponent<Rigidbody>();
        if (carrigidbody != null)
        {
            carrigidbody.centerOfMass = com.localPosition;
        }
        if (DistanceBar != null)
        {
            DistanceBar.minValue = 0f;
            DistanceBar.maxValue = 1f;   // normalized (0 to 1)
            DistanceBar.value = 0f;
        }

        startZ = transform.position.z; // store starting point


        currentFuel = maxFuel;

        EngineSound.loop = true;
        EngineSound.volume = 0.5f;
        EngineSound.pitch = 1f;
        EngineSound.Play();
        EngineSound.Pause();
      
       
    }


    private void FixedUpdate()
    {

        if (currentFuel > 0)
        {
            GetInput();
            CalculatecarMovement();
            calculatesteering();
            applytransformtowheel();
            PoweSteering();

            ConsumeFuel();
           
        }
        else
        {
            // No fuel -> stop engine
            motorTprque = 0;
            EngineSound.Pause();
            ApplyBrake();
            UiManager.GameOver();
        }
    }
    private void Update()
    {
        CalculateDistance();
    }


    private void ConsumeFuel()
    {
        if (vertical != 0 || horizontal != 0) // only consume if trying to move
        {
            currentFuel -= fuelConsumptionRate * Time.deltaTime;
            currentFuel = Mathf.Clamp(currentFuel, 0, maxFuel);

            if (UiManager != null)
                UiManager.UpdateFuelUI(currentFuel / maxFuel); // update fuel bar
        }
    }



    public void Refuel(float amount)
    {
        currentFuel += amount;
        currentFuel = Mathf.Clamp(currentFuel, 0, maxFuel);

        if (UiManager != null)
           UiManager.UpdateFuelUI(currentFuel / maxFuel);
    }


    private void CalculatecarMovement()
    {
        carspeed = carrigidbody.linearVelocity.magnitude;
        carspeedConverted = Mathf.Round(carspeed * 3.6f);



        if (Input.GetKey(KeyCode.Space))
            Handbrake = true;
        else
            Handbrake = false;

        if (Handbrake)
        {

            motorTprque = 0;
            ApplyBrake();

        }
        else
        {
            RealeseBrake();
            if (carspeedConverted < maximumspeed)
                motorTprque = maximumtorq * vertical;
            else motorTprque = 0;



            if(carspeedConverted>0|| Handbrake)
            {
                EngineSound.UnPause();
                float gearRatio = currentspeed/maximumspeed;
                int numberofGears = 6;
                int currentgear = Mathf.Clamp(Mathf.FloorToInt(gearRatio*numberofGears) +1,1,numberofGears);

                float pitchMultiplier = 0.5f + 0.5f * (carspeedConverted/ maximumspeed);
                float Volumemultiplier = 0.2f +0.8f * (carspeedConverted/ maximumspeed);

                EngineSound.pitch = Mathf.Lerp(0.5f,1.0f,pitchMultiplier)*currentgear;
                EngineSound.volume = Volumemultiplier;  
            }
            else
            {
                EngineSound.UnPause();
                EngineSound.pitch = 0.5f;
                EngineSound.volume = 0.2f;
            }

        }
        ApplyMotorTorq();
    }
    public float Carspeed()
    {
        float Speed = carrigidbody.linearVelocity.magnitude * 3.6f;
        return Speed;
    }
    private void PoweSteering()
    {
        if (horizontal == 0)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0f, 0f, 0f), Time.deltaTime);

        }
    }
    private void ApplyMotorTorq()
    {
        if (cartype == Cartype.FrontwheeldRIVE)
        {
            frontwheelrightcollider.motorTorque = motorTprque;
            frontwheelleftcollider.motorTorque = motorTprque;
        }

        else if (cartype == Cartype.RearWheelDrive) { 
        
            backwheelleftcollider.motorTorque = motorTprque;
            BackwheelRightcollider.motorTorque = motorTprque;
        }

        else if(cartype == Cartype.FourWheelDrive) {
            frontwheelrightcollider.motorTorque = motorTprque;
            frontwheelleftcollider.motorTorque = motorTprque;
            backwheelleftcollider.motorTorque = motorTprque;
            BackwheelRightcollider.motorTorque = motorTprque;
        }


    }
    private void GetInput()
    {
        if (controllMode == ControllMode.keyboard)
        {

            horizontal = Input.GetAxis("Horizontal");
            vertical = Input.GetAxisRaw("Vertical");



        }


    }

 

    private void ApplyBrake()
    {
        frontwheelleftcollider.brakeTorque = brakepower;
        frontwheelrightcollider.brakeTorque = brakepower;
        backwheelleftcollider.brakeTorque= brakepower;
        BackwheelRightcollider.brakeTorque =brakepower;
    }

    private void RealeseBrake()
    {
        frontwheelleftcollider.brakeTorque =0;
        frontwheelrightcollider.brakeTorque = 0;
        backwheelleftcollider.brakeTorque = 0;
        BackwheelRightcollider.brakeTorque = 0;
    }

    private void calculatesteering()
    {
        tireAngle = minimumsteerAngle * horizontal;
        frontwheelleftcollider.steerAngle = tireAngle;
        frontwheelrightcollider.steerAngle= tireAngle;
    }
     

    public void applytransformtowheel()
    {
        Vector3 position;
        Quaternion rotation;

        frontwheelrightcollider .GetWorldPose ( out position, out rotation );
        FrontWheeright.transform.position = position;   
        FrontWheeright .transform.rotation = rotation;

        frontwheelleftcollider.GetWorldPose(out position, out rotation);
        FrontWheeleft.transform.position = position;
        FrontWheeleft.transform.rotation = rotation;

        backwheelleftcollider.GetWorldPose (out position, out rotation);
        RearWheelLeft.transform.position = position;
        RearWheelLeft .transform.rotation = rotation;

        BackwheelRightcollider.GetWorldPose(out position, out rotation);
        RearWheelRight.transform.position = position;
        RearWheelRight .transform.rotation = rotation;

    }


    public void IncreaseLaps()
    {
        Currentlap++;
        Debug.Log( gameObject.name + "lap " + Currentlap);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if(this .Carspeed() > 5f)
        {
            if (collision.gameObject.tag == "Npc")
            {
                EngineSound.Stop();
                UiManager.GameOver();
                EngineSound.PlayOneShot(Crash);
            }
        }

      

    }
   

}
