using UnityEngine;
using System;

public class ItemError : Item
{
	const float ERROR_FORCE = 10000;
	const float ERROR_DOWN_POS = 2.5f;
	const float DESTROY_DELAY = 0.5f;

    
	private Animator animator;

	#region Unity Callbacks
	private void Start()
	{
		animator = GetComponent<Animator>();
	
	
	}
    private void OnCollisionEnter2D(Collision2D collision)
	{
		if (collision.gameObject.tag == "Ground")
		{
			if (animator != null)
				animator.SetBool("Impactground", true);

            Destroy(gameObject, DESTROY_DELAY);
			return;

        }
            
		 
			

		if (collision.gameObject.tag == "Player")
		{
			Jetpack jetpack = collision.gameObject.GetComponent<Jetpack>();
			Animator playeranimator = collision.gameObject.GetComponent<Animator>();
			//Efecto
			if (animator != null)
			{
                Debug.Log("ItemError: Trigger 'Damage' activado");
                animator.SetTrigger("Damage");
            }
			if (jetpack.Flying)
				jetpack.GetComponent<Rigidbody2D>().AddForce(Vector2.down * ERROR_FORCE);
			else
				if (jetpack.transform.position.y > 1)//Para evitar que nos unda en el suelo
				jetpack.transform.Translate(Vector2.down * ERROR_DOWN_POS);

			Recolected();
		}
        if (collision.gameObject.tag == "Platform")
            Destroy(gameObject);
    }


	#endregion
}
