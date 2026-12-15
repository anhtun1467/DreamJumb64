using UnityEngine;
public partial class LumenGame {
 Vector3 cameraVelocity;
 void LateUpdate(){if(!hero||!cam)return;
  float extent=cam.orthographicSize*cam.aspect,lookAhead=started&&!paused?Mathf.Clamp(body.linearVelocity.x*.21f,-1.45f,1.45f):0;
  float x=Mathf.Clamp(hero.transform.position.x+lookAhead,Mathf.Min(extent,CurrentMap.Width*.5f),Mathf.Max(extent,CurrentMap.Width-extent));
  float y=Mathf.Clamp(hero.transform.position.y+1.45f,3.6f,5.8f);
  cam.transform.position=Vector3.SmoothDamp(cam.transform.position,new Vector3(x,y,-10),ref cameraVelocity,.14f);
  for(int i=0;i<layers.Count;i++){int layer=i/7,j=i%7;float factor=.84f-layer*.28f;float offset=cam.transform.position.x*factor;float anchor=Mathf.Floor((cam.transform.position.x-offset)/15f)*15f;float pos=(j-3)*15+anchor+offset;layers[i].position=new Vector3(pos,cam.transform.position.y*.32f+2.1f,0);}
 }
}
