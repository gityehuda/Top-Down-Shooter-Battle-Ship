using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AllyMovement : MonoBehaviour
{
    public enum ShipState
    {
        Formation,
        Attack,
        Evade
    }
    public string allyColumn;
    [Header("Movement")]
    public float moveSpeed;
    public float rotationSpeed = 40f;
    //  public float acceleration = 2f;
    private float followDistance = 2f;
       
    public FleetLeader leader;
   // public Transform slot;     
    public Transform fleetLeader;
    public float fireRate;
    private float timeToFire;
    public Weapon[] weapons;


    //public float slotFollowStrength = 5f;
    public float combatDistance = 10f;
    //public LayerMask allyLayer;
    public LayerMask enemyLayer;

    [Header("Avoidance")]
    public float separationRadius = 2f;
    public float separationForce = 3f;
    public float distanceToStop = 40f;

    private Rigidbody2D rb2d;
    private ShipState currentState;

    [SerializeField] private Transform currentEnemy;
    private float detectionRadius = 300f;                                                 

    public bool combatMode = false;

    private void Awake()
    {
        weapons = GetComponentsInChildren<Weapon>();
    }
    float initialSpeed;
    void Start()
    {
        initialSpeed = moveSpeed;       
        rb2d = GetComponent<Rigidbody2D>();

        currentState = ShipState.Formation;
    }

    void FixedUpdate()
    {
        if(GameManager.Instance.isOver == true)
        {
            GetComponent<TrailRenderer>().enabled = false;  
        }
        //CheckCombatState();
        if (combatMode == true)
        {
            CombatMovement();
            Debug.Log("combat mode: active");
        }
        else
        {
           // FormationMovement();
        }
        CombatMovement();
    }

    Vector2 direction;
    //bool combat = false;
    void CombatMovement()
    {
        //if (currentEnemy == null)
        //    return;

        //Vector2 direction = ((Vector2)currentEnemy.position - rb2d.position).normalized;

        //Vector2 separation = GetSeparationForce();

        //Vector2 finalDirection = (direction + separation).normalized;

        //float angle =
        //    Mathf.Atan2(finalDirection.y, finalDirection.x)
        //    * Mathf.Rad2Deg - 90f;

        //rb2d.rotation =
        //    Mathf.MoveTowardsAngle(
        //        rb2d.rotation,
        //        angle,
        //        rotationSpeed * Time.fixedDeltaTime
        //    );

        //rb2d.velocity = transform.up * moveSpeed;


        //if(combatMode == false)
        //{
        //    rb2d.velocity = Vector2.zero;
        //    combatMode = true;
        //}
        //else
        //{

        if (currentEnemy != null)
        {
            Vector2 enemyPosition = currentEnemy.position;
            Vector2 separation = GetSeparationForce();
            Vector2 desiredPosition = enemyPosition + separation;
            //float angle = Mathf.Atan2(finalDirection.y, finalDirection.x) * Mathf.Rad2Deg - 90f;
            //rb2d.rotation = Mathf.MoveTowardsAngle(rb2d.rotation, angle, rotationSpeed * Time.fixedDeltaTime);
            Debug.Log("distance: " + Vector2.Distance(currentEnemy.position, transform.position));
            direction = currentEnemy.position - transform.position;
            Vector2 newPosition = Vector2.MoveTowards(rb2d.position, desiredPosition, moveSpeed * Time.deltaTime);
            rb2d.MovePosition(newPosition);

            if (ProximityCheck())
            {
                if (Vector2.Distance(currentEnemy.position, transform.position) <= distanceToStop + distanceToStop)
                {
                    float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                    transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 0, angle), rotationSpeed * Time.deltaTime);
                    // Debug.Log("Distance to Stop " + distanceToStop);
                    moveSpeed = 0;
                    Shoot();
                    Debug.Log("Ally is close");
                }
            }

            if (Vector2.Distance(currentEnemy.position, transform.position) <= distanceToStop)
            {
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 0, angle), rotationSpeed * Time.deltaTime);
                // Debug.Log("Distance to Stop " + distanceToStop);
                moveSpeed = 0;
                Shoot();
            }
            else
            {

                moveSpeed = initialSpeed;
                RotateTowardTarget();
            }

        
        }

        else
        {
            currentEnemy = FindNearbyEnemy();
        }
        // }
    
    }

    private Vector2 GetSeparationForce()
    {
        Collider2D[] nearby =
        Physics2D.OverlapCircleAll(transform.position, separationRadius);

        Vector2 force = Vector2.zero;

        foreach (Collider2D col in nearby)
        {
            if (col.gameObject == gameObject)
                continue;

            if (col.gameObject.tag == "Ally")
            {
                Vector2 away =
                    (Vector2)(transform.position - col.transform.position);

                float distance = away.magnitude;

                if (distance > 0.01f)
                {
                    force += away.normalized / distance;
                }
            }
        }

        return force.normalized;
    }

    private float allyStopDistance = 40f;

    private bool ProximityCheck()
    {
        Collider2D[] nearby = Physics2D.OverlapCircleAll(transform.position, allyStopDistance);

        foreach(Collider2D col in nearby)
        {
            if (col.gameObject == gameObject)
            {
                continue;
            }
            if(col.gameObject.tag == "Ally")
            {
                return true;
            }
        }
        return false;   
    }

    //private void MoveToSlot()
    //{
    //    Vector2 avoidForce = GetSeparationForce();

    //    Vector2 finalTarget =
    //        targetPosition +
    //        avoidForce * separationForce;

    //    Vector2 dir =
    //        (finalTarget - rb2d.position).normalized;

    //    float angle =
    //        Vector2.SignedAngle(
    //            transform.up,
    //            dir
    //        );

    //    float rotateAmount =
    //        Mathf.Clamp(
    //            angle,
    //            -rotationSpeed * Time.fixedDeltaTime,
    //            rotationSpeed * Time.fixedDeltaTime
    //        );

    //    rb2d.MoveRotation(
    //        rb2d.rotation + rotateAmount
    //    );

    //    rb2d.velocity =
    //        transform.up * moveSpeed;
    //}

    void FormationMovement()
    {
        if (fleetLeader is null) return;
        
        Vector2 followPos = (Vector2)fleetLeader.position - (Vector2)fleetLeader.up * followDistance;

        // Direction to follow position
        Vector2 dir = followPos - (Vector2)transform.position;

        // Rotate smoothly
        float angle =
            Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;

        Quaternion targetRot =
            Quaternion.Euler(0, 0, angle);

        transform.rotation =
            Quaternion.Slerp(
                transform.rotation,
                targetRot,
                rotationSpeed * Time.fixedDeltaTime
            );

        // Move forward
       // rb2d.velocity = transform.up * moveSpeed;
       rb2d.MovePosition(rb2d.position + (Vector2) transform.up * moveSpeed * Time.fixedDeltaTime);    

    }

    void RotateShip(Vector2 direction)
    {
        float rotateAmount = Vector3.Cross(transform.up, direction).z;
        rb2d.angularVelocity = rotateAmount * rotationSpeed;       
    }

    //void CheckCombatState()
    //{
    //    Collider2D enemy = Physics2D.OverlapCircle(transform.position, combatDistance, enemyLayer);
    //    if(enemy != null)
    //    {
    //        combatMode = true;  
    //        currentEnemy = enemy.transform;                     
    //    }

    //}
    private void RotateTowardTarget()
    {
        Vector2 targetDirection = currentEnemy.position - transform.position;
        float angle = Mathf.Atan2(targetDirection.y, targetDirection.x) * Mathf.Rad2Deg - 90f;
        Quaternion q = Quaternion.Euler(new Vector3(0, 0, angle));
        transform.localRotation = Quaternion.Slerp(transform.localRotation, q, rotationSpeed);
    }

    private Transform FindNearbyEnemy()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, detectionRadius);
        float closestDistance = Mathf.Infinity;
        Transform closestEnemy = null;

        foreach(Collider2D enemy in enemies)
        {
            if (enemy.tag == "Enemy")
            {
                float distance = Vector2.Distance(transform.position, enemy.transform.position);

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestEnemy = enemy.transform;
                }
            
            }
         
        }

        return closestEnemy;          
    }

    private void Shoot()
    {
        if (timeToFire <= 0)
        {
            foreach (Weapon weapon in weapons)
            {
                weapon.Fire();
                timeToFire = fireRate;
                 Debug.Log("Shooted");
            }
           
          
        }
        else
        {
            timeToFire -= Time.deltaTime;
        }
    }

}
