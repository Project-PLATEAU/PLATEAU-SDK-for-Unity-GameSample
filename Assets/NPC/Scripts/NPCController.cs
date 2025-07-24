using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PLATEAU.Samples;

public class NPCController : MonoBehaviour
{
    public enum NPCState
    {
        Stroll
    };

    [SerializeField] private float walkSpeed = 1f;
    private CharacterController characterController;
    private Animator animator;
    private PathManage pathManage;
    private AudioSource audioSource;

    private Vector3 velocity;
    private float arrivedDistance = 1.7f;
    private float speed;
    private Vector3 direction;
    private Vector3 NPCDestination;

    private GameObject pastRoadObj;
    private GameObject currentRoadObj;
    private GameObject nextRoadObj;

    private NPCState state;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        pathManage = GameObject.Find("RoadObjects").GetComponent<PathManage>();
        audioSource = GetComponent<AudioSource>();

        velocity = Vector3.zero;
        SetState(NPCState.Stroll);

        // ループで音を再生（歩行中のざわめき等）
        if (audioSource != null)
        {
            audioSource.loop = true;
            audioSource.Play();
        }
    }

    void Update()
    {
        if (state == NPCState.Stroll)
        {
            animator.SetFloat("MoveSpeed", speed);

            direction = (NPCDestination - transform.position).normalized;
            velocity = direction * speed;

            // NPCが進行方向を向くように回転（地面と平行に）
            Vector3 flatDirection = new Vector3(direction.x, 0f, direction.z);
            if (flatDirection != Vector3.zero)
            {
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(flatDirection), Time.deltaTime * 5f);
            }

            float currentDistance = Vector3.Distance(transform.position, NPCDestination);
            if (currentDistance < arrivedDistance)
            {
                pastRoadObj = currentRoadObj;
                currentRoadObj = nextRoadObj;
                nextRoadObj = pathManage.GetRandomNeighbor(currentRoadObj, pastRoadObj);
                SetNPCDestination(nextRoadObj.GetComponent<Renderer>().bounds.center);
            }

            velocity.y += Physics.gravity.y * Time.deltaTime;
            characterController.Move(velocity * Time.deltaTime);
        }
    }

    public void SetState(NPCState tempState)
    {
        state = tempState;

        if (state == NPCState.Stroll)
        {
            speed = walkSpeed;
            animator.SetFloat("MoveSpeed", walkSpeed);
            nextRoadObj = pathManage.GetNearestRoadObject(transform);
            currentRoadObj = nextRoadObj;
            SetNPCDestination(nextRoadObj.GetComponent<Renderer>().bounds.center);
        }
    }

    public void SetNPCDestination(Vector3 destination)
    {
        NPCDestination = destination;
    }
}

