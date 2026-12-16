using UnityEngine;
using System.Collections.Generic;
public partial class LumenGame {
 float runCycle;
 const float ArtworkFootY=-.53f;
 void ResetCharacterPose(){
  runCycle=0;
  heroSR.transform.localPosition=new Vector3(0,-.06f,0);
  heroSR.transform.localRotation=Quaternion.identity;
  heroSR.transform.localScale=Vector3.one;
 }
 void AnimateCharacterPose(float dt){
  float velocity=body.linearVelocity.x;
  float runWeight=Mathf.Clamp01(Mathf.Abs(velocity)/SelectedHero.Speed);
  float impact=landingImpact;
  landingImpact=Mathf.MoveTowards(landingImpact,0,dt*4.5f);
  float squash=grounded?impact*.15f:0;
  float stretch=grounded||onLadder?0:Mathf.Clamp01(Mathf.Abs(body.linearVelocity.y)/14f)*.08f;
  float breath=grounded&&runWeight<.1f?Mathf.Sin(clock*3f)*.025f:0;
  var scale=new Vector3(1+squash*.7f-stretch*.4f,1-squash+stretch+breath,1);
  float tilt=onLadder?0:-Mathf.Clamp(velocity/SelectedHero.Speed,-1,1)*6f;
  var visual=heroSR.transform;
  float blend=1-Mathf.Exp(-dt*20);
  visual.localScale=Vector3.Lerp(visual.localScale,scale,blend);
  visual.localRotation=Quaternion.Slerp(visual.localRotation,Quaternion.Euler(0,0,tilt),blend);
  // Pin the visual boot line while scaling. Physics stays on the unanimated parent.
  visual.localPosition=new Vector3(0,-.06f+ArtworkFootY*(1-visual.localScale.y),0);
  runCycle=Mathf.Repeat(runCycle+dt*(4+9*runWeight),heroFrames.Length);
 }
 void AnimateFrame(){
  AnimateCharacterPose(Time.deltaTime);
  if(iframes>1.2f)heroSR.sprite=heroHurt;
  else if(onLadder)heroSR.sprite=heroClimb[climbInput==0?0:(int)(clock*10)%4];
  else if(skillTime>0)heroSR.sprite=heroSkill;
  else if(!grounded)heroSR.sprite=body.linearVelocity.y>.05f?heroAir:heroFall;
  else if(Mathf.Abs(body.linearVelocity.x)>.35f)heroSR.sprite=heroFrames[(int)runCycle];
  else heroSR.sprite=heroIdle[(int)(clock*2)%2];
  heroSR.flipX=facing<0;heroSR.enabled=iframes==0||(int)(clock*14)%2==0;
  foreach(var it in items)if(it.go.activeSelf){it.go.transform.position=it.origin+Vector2.up*Mathf.Sin(clock*3+it.origin.x)*.075f;it.sr.sprite=gems[(int)(clock*5)%2];}
  foreach(var e in enemies)if(e.body.gameObject.activeSelf)e.sr.sprite=slimes[(int)(clock*7)%2];

}
}


