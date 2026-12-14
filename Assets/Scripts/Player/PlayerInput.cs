using UnityEngine;
public partial class LumenGame {
 bool previousTouchJump,previousTouchSkill;
 bool InButton(Vector2 point,float x,float y,float w,float h)=>new Rect(x,y,w,h).Contains(point);
 void ReadTouchControls(){
  touchLeft=touchRight=touchUp=touchDown=false;bool j=false,k=false;float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);Vector2 offset=new Vector2((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2);
  foreach(var touch in Input.touches){if(touch.phase==TouchPhase.Ended||touch.phase==TouchPhase.Canceled)continue;Vector2 point=(new Vector2(touch.position.x,Screen.height-touch.position.y)-offset)/scale;
   touchLeft|=InButton(point,18,620,86,82);touchRight|=InButton(point,115,620,86,82);touchUp|=InButton(point,862,620,77,82);touchDown|=InButton(point,945,620,77,82);k|=InButton(point,1038,620,105,82);j|=InButton(point,1154,620,108,82);
  }
  if(Input.touchCount==0&&Input.GetMouseButton(0)){Vector2 point=(new Vector2(Input.mousePosition.x,Screen.height-Input.mousePosition.y)-offset)/scale;touchLeft=InButton(point,18,620,86,82);touchRight=InButton(point,115,620,86,82);touchUp=InButton(point,862,620,77,82);touchDown=InButton(point,945,620,77,82);k=InButton(point,1038,620,105,82);j=InButton(point,1154,620,108,82);}
  if(j&&!previousTouchJump)jumpBuffer=.16f;if(k&&!previousTouchSkill)skillPressed=true;previousTouchJump=j;previousTouchSkill=k;
 }
 void ReadFrameInput(){
  float dt=Time.deltaTime;clock+=dt;iframes=Mathf.Max(0,iframes-dt);jumpBuffer=Mathf.Max(0,jumpBuffer-dt);ReadTouchControls();
  inputX=(Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow)||touchRight?1:0)-(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow)||touchLeft?1:0);
  climbInput=(Input.GetKey(KeyCode.W)||Input.GetKey(KeyCode.UpArrow)||touchUp?1:0)-(Input.GetKey(KeyCode.S)||Input.GetKey(KeyCode.DownArrow)||touchDown?1:0);
  if(Input.GetKeyDown(KeyCode.Space))jumpBuffer=.16f;jumpHeld=Input.GetKey(KeyCode.Space)||previousTouchJump;
 }
}
