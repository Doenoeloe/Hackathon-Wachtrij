using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WachtrijLogic : MonoBehaviour
{
    [SerializeField] private GameObject[] peopleInsideRow;
    [SerializeField] private Transform[] destinationPoints;
    [SerializeField] private float rowSpeed = 2f;
    private Dictionary<GameObject, int> checkpointStata = new Dictionary<GameObject, int>();
   
    [SerializeField] private float moveInterval = 2.5f;
    [SerializeField] private float stepDistance = 0.5f;
    
    private void Start()
    {
        foreach (var person in peopleInsideRow)
        {
            int currentIndex = person.GetComponent<Visitor>().currentDestinationPoint;
            checkpointStata.Add(person, currentIndex);
        }
        if (peopleInsideRow.Length > 0)
        {
            StartCoroutine(MovePeopleInsideRow());
        }
    }
    

    private IEnumerator MovePeopleInsideRow()
    {

        bool anyoneLeft = true;

        while (peopleInsideRow.Length > 0)
        { 
            yield return new WaitForSeconds(moveInterval);


            for (int i = 0; i < peopleInsideRow.Length; i++)
            {
                GameObject person = peopleInsideRow[i];
                if (person == null)
                    continue;
                
                int checkpointIndex = checkpointStata[person];
                Vector3 targetPos = destinationPoints[checkpointIndex].position;

                person.transform.position = Vector3.MoveTowards(
                    person.transform.position,
                    targetPos,
                    stepDistance
                );

                if (person.transform.position == targetPos)
                {
                    checkpointIndex++;

                    if (checkpointIndex >= destinationPoints.Length)
                    {
                        checkpointStata.Remove(person);
                        Destroy(person);
                        continue;
                    }

                    checkpointStata[person] = checkpointIndex;
                }
            }
        }
    }
    
}
