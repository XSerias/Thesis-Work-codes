using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnvironmentArea : MonoBehaviour
{
    //others
    private NPCwalking NPCwalking;
    private BoostPad[] boostPads;
    private RotatingObstacle[] rotatingObstacles;
    private StarSpawner starSpawner;
    private Elevator elevator;
    private Piston[] pistons;
    private PushableObjects pushableObjects;
    //gates
    private Gates gates;    

    public void Awake()
    {  //gates
        
        gates = GetComponentInChildren<Gates>();
        //others
        NPCwalking = GetComponentInChildren<NPCwalking>();
        starSpawner = GetComponentInChildren<StarSpawner>();
        boostPads = GetComponentsInChildren<BoostPad>();
        rotatingObstacles = GetComponentsInChildren<RotatingObstacle>();
        elevator = GetComponentInChildren<Elevator>();
        pistons = GetComponentsInChildren<Piston>();
        pushableObjects = GetComponentInChildren<PushableObjects>();
    }

    public void ResetArea()
    {
        gates.ResetGates();

        //others
        if (rotatingObstacles != null)
        {
            foreach (RotatingObstacle rot in rotatingObstacles)
            {
                rot.ResetRotationObstacle();
            }
        }
        
        if (NPCwalking != null) NPCwalking.ResetNPC();

        if (pistons != null) 
        {
            foreach (Piston piston in pistons)
            {
                piston.ResetPiston();
            }
        }
        
        if (elevator != null) elevator.ResetElevator();

        if (boostPads != null) 
        { 
            foreach (BoostPad pad in boostPads) 
            { 
                pad.ResetPad(); 
            } 
        }
        if (starSpawner != null) starSpawner.ResetStars();
        if (pushableObjects != null) pushableObjects.ResetPushableObjects();
        
    }
    

    
}
