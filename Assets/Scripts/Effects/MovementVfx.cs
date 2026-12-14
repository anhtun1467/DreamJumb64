using UnityEngine;
using System.Collections.Generic;
public partial class LumenGame{
 class VfxEntry{public SpriteRenderer sr;public Vector2 velocity;public float remaining,lifetime,startScale;public Color color;public bool trail;}
 readonly List<VfxEntry> vfx=new List<VfxEntry>();SpriteRenderer shieldRing;Sprite sparkSprite;float trailTimer,dustTimer;
 void ResetVfx(){vfx.Clear();shieldRing=null;trailTimer=dustTimer=0;cameraVelocity=Vector3.zero;}
 void CreateHeroVfx(){sparkSprite=LumenSpriteLibrary.Get("Effects/Spark",()=>LumenArt.Spark());var ring=LumenSpriteLibrary.Get("Effects/SkillRing",()=>LumenArt.SkillRing());shieldRing=SpriteObj("Shield aura",ring,spawn,11,groups["Effects"]);shieldRing.enabled=false;}
 VfxEntry GetVfx(Sprite sprite,Vector2 pos,Color color,float life,float scale,bool trail=false){
  if(visualQuality==0||!level)return null;VfxEntry e=null;foreach(var v in vfx)if(v.remaining<=0){e=v;break;}if(e==null){if(vfx.Count>=84)return null;e=new VfxEntry{sr=SpriteObj("Skill particle",sprite,pos,trail?9:12,groups["Effects"])};vfx.Add(e);}
  e.remaining=e.lifetime=life;e.startScale=scale;e.color=color;e.trail=trail;e.sr.sprite=sprite;e.sr.sortingOrder=trail?9:12;e.sr.transform.position=pos;e.sr.transform.localScale=Vector3.one*scale;e.sr.color=color;e.sr.enabled=true;e.velocity=Vector2.zero;return e;
 }
 void SpawnBurst(Vector2 pos,Color color,int count,float duration){if(!sparkSprite)return;count=visualQuality==2?count:count/2;for(int i=0;i<count;i++){var e=GetVfx(sparkSprite,pos+Random.insideUnitCircle*.08f,color,duration,Random.Range(.55f,1.2f));if(e!=null)e.velocity=Random.insideUnitCircle*3.4f+Vector2.up*.65f;}}
 void TickVfx(float dt){
  foreach(var e in vfx){if(e.remaining<=0)continue;e.remaining-=dt;if(e.remaining<=0){e.sr.enabled=false;continue;}float ratio=e.remaining/e.lifetime;var col=e.color;col.a*=ratio;e.sr.color=col;if(!e.trail){e.sr.transform.position+=(Vector3)(e.velocity*dt);e.velocity*=Mathf.Pow(.25f,dt);e.sr.transform.localScale=Vector3.one*e.startScale*ratio;}}
  if(!hero)return;if(shieldRing){shieldRing.transform.position=body.position;shieldRing.enabled=shielded&&visualQuality>0;shieldRing.transform.localScale=Vector3.one*(.86f+.05f*Mathf.Sin(clock*9));shieldRing.color=new Color(.54f,.82f,1,.8f);}
  trailTimer-=dt;dustTimer-=dt;
  if(heroIndex==0&&skillTime>0&&trailTimer<=0){trailTimer=.035f;var e=GetVfx(heroSR.sprite,body.position,new Color(1,.75f,.35f,.48f),.22f,.95f,true);if(e!=null)e.sr.flipX=heroSR.flipX;}
  else if(skillTime>0&&heroIndex>=2&&trailTimer<=0){trailTimer=.075f;SpawnBurst(body.position-Vector2.up*.35f,SelectedHero.Accent,3,.36f);}
  if(grounded&&Mathf.Abs(body.linearVelocity.x)>2.5f&&dustTimer<=0){dustTimer=.095f;SpawnBurst(body.position-Vector2.up*.55f,new Color(.7f,.83f,.65f,.65f),2,.25f);}
 }
}
