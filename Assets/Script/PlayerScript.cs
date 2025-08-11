using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.Mathematics;
using Unity.Properties;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    
    private bool biTanCong = false; 
    private float tocDoLeo = 3f;
    private bool dangLeo = false;
    private bool tanCong = false;
    private float vanToc = 3f;
    private float tocDo = 1f;
    private bool duoiDat = true;
    private float nhayCao = 190f;
    private float roiXuong = 3f;
    private bool chuyenHuong = false;
    private bool quayPhai = true;
    private Rigidbody2D r2d;
    private Animator hoatHoa;
    

    private int playerLayer;
    private int groundLayer;

    void Start()
    {
        r2d = GetComponent<Rigidbody2D>();
        hoatHoa = GetComponentInChildren<Animator>();

        playerLayer = LayerMask.NameToLayer("Player");
        groundLayer = LayerMask.NameToLayer("NenDat");

    }

    // Update is called once per frame
    void Update()
    {
        hoatHoa.SetFloat("TocDo",tocDo);
        hoatHoa.SetBool("DuoiDat", duoiDat);
        hoatHoa.SetBool("ChuyenHuong", chuyenHuong);
        hoatHoa.SetBool("TanCong", tanCong);
        hoatHoa.SetBool("LeoThang", dangLeo);
        hoatHoa.SetBool("BiTanCong", biTanCong);
        

        NhayLen();

        if (Input.GetKeyDown(KeyCode.F) && !tanCong)
        {
            StartCoroutine(TanCong());
        }
    }

    private void FixedUpdate()
    {
        DiChuyen();
        if (dangLeo)
        {
            float giaTriLeo = Input.GetAxis("Vertical");
            r2d.velocity = new Vector2(r2d.velocity.x, giaTriLeo * tocDoLeo);
        }
      

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Ladder"))
        {
            dangLeo = false;
            r2d.gravityScale = 1f;
            Physics2D.IgnoreLayerCollision(playerLayer, groundLayer, false);

        }
    }
    void DiChuyen()
    {
        
        float phimDiChuyenTraiPhai = Input.GetAxis("Horizontal");
        r2d.velocity = new Vector2(vanToc*phimDiChuyenTraiPhai, r2d.velocity.y);
        tocDo = Mathf.Abs(vanToc * phimDiChuyenTraiPhai);
        if (phimDiChuyenTraiPhai > 0 && !quayPhai) HuongMat();
        
        if (phimDiChuyenTraiPhai < 0 && quayPhai) HuongMat();
        

    }

    void HuongMat()
    {
       quayPhai = !quayPhai;
       Vector2 huongQuay = transform.localScale;
        huongQuay.x *= -1;
        transform.localScale = huongQuay;
        //if (tocDo > 0) StartCoroutine(playerChuyenHuong());
    }

    void NhayLen()
    {
        if(Input.GetKeyDown(KeyCode.Space) && duoiDat == true)
        {
            r2d.AddForce((Vector2.up) * nhayCao);
            duoiDat = false;
        }
        if(r2d.velocity.y < 0)
        {
           r2d.velocity += Vector2.up * Physics2D.gravity.y * (roiXuong -1)*Time.deltaTime;
        }
    }


    IEnumerator HuyBoxSau2s(GameObject box)
    {
        yield return new WaitForSeconds(2f); // chờ 1 giây
        Destroy(box); // xóa Box khỏi game
    }



    IEnumerator TanCong()
    {
        tanCong = true;
        //hoatHoa.SetBool("TanCong", true);

        yield return new WaitForSeconds(0.8f);

        tanCong = false;
      //  hoatHoa.SetBool("TanCong", false);

    }

    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ladder"))
        {
            dangLeo = true;
            r2d.gravityScale = 0;

            Physics2D.IgnoreLayerCollision(playerLayer, groundLayer, true);
        }
        if (collision.tag == "NenDat")
        {
            duoiDat = true;
        }

        if (collision.CompareTag("Hammer"))
        {
            biTanCong = true;
            
        }
        if (collision.CompareTag("Box"))
        {
            Animator boxAnim = collision.GetComponent<Animator>();
            if (boxAnim != null)
            {
                boxAnim.SetBool("VaCham", true);
                StartCoroutine(HuyBoxSau2s(collision.gameObject));
            }

        }

    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.tag == "NenDat")
        {
            duoiDat = true;
        }
    }
  
}
