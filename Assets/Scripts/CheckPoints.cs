using System;
using System.Collections;
using UnityEngine;

public class CheckPoints : MonoBehaviour
{
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag == "Rover")
        {
            if (this.transform.CompareTag("Checkpoints"))
            {
                GetComponent<Collider>().enabled = false;

                CheckpointData._currentCheckpoint = this.transform.position;
                CheckpointData._numOfCheckpointsCaptured += 1;

                StartCoroutine(LerpDissolveValue(1));
                Destroy(this.gameObject, 1);
            }
            else if (this.transform.CompareTag("StartPoint"))
            {
                CheckpointData._currentCheckpoint = this.transform.position;
                StartCoroutine(LerpDissolveValue(5));
                //transform.GetComponentInChildren<Renderer>().material.SetFloat("_Dissolve", 0.5f);

                Destroy(this.gameObject, 5);
            }
            else if (this.transform.CompareTag("RespwanPoint")) 
            {
                StartCoroutine(LerpDissolveValue(1));
                Destroy(this.gameObject, 1);
            }
            else if (this.transform.CompareTag("EndPoint"))
            {
                //TODO:: Check if all checkpoints are captured/
                
                if(CheckpointData._numOfCheckpointsCaptured == CheckpointData._numOfCheckpoints) 
                {
                    GameManager.Instance.StopTimer();

                    StartCoroutine(LerpDissolveValue(1));
                    GameManager.Instance.DisableRoverController();

                    UIManager.Instance.restartMenu.SetActive(true);
                }
                else
                {
                    //if no, show prompt
                }
            }
        }
    }

     IEnumerator LerpDissolveValue(float duration) 
    {
        float elspedTime = 0;
        float lerpedValue = 0;

        Material mat = transform.GetComponentInChildren<Renderer>().material;
        while (elspedTime < duration) 
        {
            elspedTime += Time.deltaTime;
            lerpedValue = Mathf.Lerp(0, 1, elspedTime/duration);

            mat.SetFloat("_Dissolve", lerpedValue);
            yield return null;
        }

        mat.SetFloat("_Dissolve", 1);
    }
}
