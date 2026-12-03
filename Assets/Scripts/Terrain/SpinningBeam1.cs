using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpinningBeam1 : MonoBehaviour
{
	public float minSpeed = 1f;
  public float maxSpeed = 5f;
  private float speed;
    private int direction;
    private float timer = 0f;
    public float changeInterval = 3f;


  void Start()
  {
    speed = Random.Range(minSpeed,maxSpeed);
    direction = Random.value > 0.5f ? 1:-1;

  }


    void Update()
    {
		transform.Rotate(0f, 0f, speed *direction * Time.deltaTime / 0.01f, Space.Self);
        timer = timer + Time.deltaTime;
        if (timer>= changeInterval)
        {

            speed = Random.Range(minSpeed, maxSpeed);
            direction = Random.value > 0.5f ? 1 : -1;
            timer = 0f; //rest the timer
        }
	}
}
