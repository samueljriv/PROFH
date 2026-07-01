using UnityEngine;

public class Death : MonoBehaviour
{
    public virtual void DoDeath()
    {
        if (gameObject.name == "Player")
        {
//            if (GameManager.instance.Lives > 0)
 //           {
 //               GameManager.instance.Lives -= 1;
  //              GameManager.instance.UpdateLivesText();
    //            gameObject.GetComponent<Transform>().position = new Vector3(0, 0, 0);
      //      }
        //    else
          //  {
                GameManager.instance.EndGame();
        //    }
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
