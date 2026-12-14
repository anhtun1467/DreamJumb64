using UnityEngine;
public struct TouchControlLayout {
 public Rect Left,Right,Up,Down,Stick,Jump,Skill,Sprint;
 public Rect MovementArea=>Rect.MinMaxRect(Left.xMin-8,Up.yMin-8,Right.xMax+8,Left.yMax+8);
 public static TouchControlLayout Build(Rect safe,float scale){
  float k=Mathf.Clamp(scale,.8f,1.2f),pad=18,bottom=safe.yMax-pad,left=safe.xMin+pad,right=safe.xMax-pad;
  float move=108*k,gap=12,climb=86*k,action=126*k,ability=108*k;
  TouchControlLayout l=new TouchControlLayout();
  l.Left=new Rect(left,bottom-move,move,move);l.Right=new Rect(left+move+gap,bottom-move,move,move);
  l.Up=new Rect(left+(move-climb)*.5f,bottom-move-gap-climb,climb,climb);l.Down=new Rect(left+move+gap+(move-climb)*.5f,bottom-move-gap-climb,climb,climb);
  float stick=192*k;l.Stick=new Rect(left,bottom-stick,stick,stick);
  l.Jump=new Rect(right-action,bottom-action,action,action);
  l.Skill=new Rect(l.Jump.xMin-gap-ability,bottom-ability,ability,ability);
  l.Sprint=new Rect(right-ability,bottom-action-gap-ability,ability,ability);
  return l;
 }
 public static Vector2 StickValue(Vector2 position,Rect rect){var v=(position-rect.center)/(rect.width*.37f);v=Vector2.ClampMagnitude(v,1);float m=v.magnitude;if(m<.16f)return Vector2.zero;return v.normalized*((m-.16f)/.84f);}
}
public partial class LumenGame {
 int mobileControlMode;float mobileControlScale=1f,mobileControlOpacity=.76f;bool showDesktopControls=true;
 TouchControlLayout ControlLayout(){
  float scale=Mathf.Max(.01f,Mathf.Min(Screen.width/1280f,Screen.height/720f));
  Vector2 offset=new Vector2((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2);
  Rect safe=Screen.safeArea;
  float x1=Mathf.Clamp((safe.xMin-offset.x)/scale,0,1280),x2=Mathf.Clamp((safe.xMax-offset.x)/scale,0,1280);
  float y1=Mathf.Clamp((Screen.height-safe.yMax-offset.y)/scale,0,720),y2=Mathf.Clamp((Screen.height-safe.yMin-offset.y)/scale,0,720);
  return TouchControlLayout.Build(Rect.MinMaxRect(x1,y1,x2,y2),mobileControlScale);
 }
 Vector2 LogicalPoint(Vector2 screenPoint){float scale=Mathf.Max(.01f,Mathf.Min(Screen.width/1280f,Screen.height/720f));Vector2 offset=new Vector2((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2);return(new Vector2(screenPoint.x,Screen.height-screenPoint.y)-offset)/scale;}
 bool ControlsVisible=>Application.isMobilePlatform||showDesktopControls;
 void LoadControlSettings(){mobileControlMode=Mathf.Clamp(PlayerPrefs.GetInt("Lumen.ControlMode",0),0,1);mobileControlScale=Mathf.Clamp(PlayerPrefs.GetFloat("Lumen.ControlScale",1),.8f,1.2f);mobileControlOpacity=Mathf.Clamp(PlayerPrefs.GetFloat("Lumen.ControlOpacity",.76f),.35f,1);showDesktopControls=PlayerPrefs.GetInt("Lumen.DesktopControls",1)!=0;}
 void StoreControlSettings(){PlayerPrefs.SetInt("Lumen.ControlMode",mobileControlMode);PlayerPrefs.SetFloat("Lumen.ControlScale",mobileControlScale);PlayerPrefs.SetFloat("Lumen.ControlOpacity",mobileControlOpacity);PlayerPrefs.SetInt("Lumen.DesktopControls",showDesktopControls?1:0);PlayerPrefs.Save();}
}
