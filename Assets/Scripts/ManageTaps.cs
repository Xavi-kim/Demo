using UnityEngine;

public class ManageTaps : MonoBehaviour
{
   
   [SerializeField] ScriptableObjHealing healing;

    [SerializeField] int tapCount = 0;
   public bool canMerge = false;
   Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
        if(GetComponent<BoxCollider2D>() == null) gameObject.AddComponent<BoxCollider2D>();
    }

    private bool DetectTouch()
    {
        Vector3 inputPos;

        if (Input.GetMouseButtonDown(0))
        {
            inputPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }
        else if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            inputPos = Camera.main.ScreenToWorldPoint(Input.GetTouch(0).position);
        }
        else return false;

        inputPos.z = 0f;
        

        Collider2D hit = Physics2D.OverlapPoint(inputPos);

        
        
        if (hit != null && hit.gameObject == gameObject)
        {
            Debug.Log("click");
            return true;
        }
        else return false;
                 
        
    }

    void Update()
    {
        if (DetectTouch())
        {
            if(tapCount < healing.tapNeeded) tapCount++;
            else if(tapCount == healing.tapNeeded)
            {
                tapCount++;
                canMerge = true;
                anim.SetTrigger("Healed");
                anim.SetBool("HealedAfter", true);
            } 
        }
    }
}
