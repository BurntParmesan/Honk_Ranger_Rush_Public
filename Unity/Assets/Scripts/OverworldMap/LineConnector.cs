using UnityEngine;

public class LineConnector : MonoBehaviour
{
    
    public GameObject lineGO;
    LineRenderer lineRend;
    //public Transform node1;
    //public Transform node2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //lineRend = GetComponent<LineRenderer>();
        //lineGO = (GameObject)Instantiate(lineGO);
        //lineRend = lineGO.gameObject.GetComponent<LineRenderer>();
        //lineRend.positionCount = 2;
        //lineRend.startWidth = 1f;
        //lineRend.endWidth = 1f;
        //lineRend.startColor = Color.black;
        //lineRend.endColor = Color.black;
        //lineRend.sortingOrder = 1;

        //if (node1 != null && node2 != null)
        //{
        //    Vector3 nPos1 = node1.position;
        //    Vector3 nPos2 = node2.position;

        //    //Canvas Screen space overlay
        //    //lineRend.SetPosition(0, Camera.main.ScreenToWorldPoint(new Vector3(nPos1.x, nPos1.y, 10)));
        //    //lineRend.SetPosition(1, Camera.main.ScreenToWorldPoint(new Vector3(nPos2.x, nPos2.y, 10)));

        //    //Canvas Screen space camara
        //    lineRend.SetPosition(0, nPos1);
        //    lineRend.SetPosition(1, nPos2);
        //}

        
    }
    
    // Update is called once per frame
    void Update()
    {
       
       
    }

    public GameObject GenerateLineConnection(Transform node1, Transform node2)
    {
        if (node1 != null && node2 != null)
        {
            lineGO = (GameObject)Instantiate(lineGO);
            lineRend = lineGO.gameObject.GetComponent<LineRenderer>();
            lineRend.positionCount = 2;
            lineRend.startWidth = 0.1f;
            lineRend.endWidth = 0.1f;
            lineRend.startColor = Color.black;
            lineRend.endColor = Color.black;
            lineRend.sortingOrder = 1;
            Vector3 nPos1 = node1.position;
            Vector3 nPos2 = node2.position;

            //Canvas Screen space overlay
            //lineRend.SetPosition(0, Camera.main.ScreenToWorldPoint(new Vector3(nPos1.x, nPos1.y, 10)));
            //lineRend.SetPosition(1, Camera.main.ScreenToWorldPoint(new Vector3(nPos2.x, nPos2.y, 10)));

            //Canvas Screen space camara
            lineRend.SetPosition(0, nPos1);
            lineRend.SetPosition(1, nPos2);
            
        }
        return lineGO;
    }
}
