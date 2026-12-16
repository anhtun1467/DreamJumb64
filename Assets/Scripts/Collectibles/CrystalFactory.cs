using UnityEngine;
using System.Collections.Generic;
public partial class LumenGame {
 class Item {public GameObject go;public Vector2 origin;public SpriteRenderer sr;}
 void Gem(Vector2 p,bool bonus=false){var sr=SpriteObj("Crystal",gems[0],p,5);if(bonus)sr.transform.localScale=Vector3.one*1.15f;Trigger(sr.gameObject,new Vector2(.42f,.6f),bonus?"SecretGem":"Gem");items.Add(new Item{go=sr.gameObject,origin=p,sr=sr});}

}
