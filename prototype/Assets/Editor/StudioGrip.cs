using UnityEngine;

public static partial class RacerVisualFactory
{
    // Aim each shoulder's local Z axis at the palm. Scaling just this axis
    // allows a bent arm to reach the wheel through driver lean and suspension.
    static void FitGrips(Transform driver,Transform wheel,int id)
    {
        for(int side=-1;side<=1;side+=2)
        {
            Vector3 shoulder=new Vector3(side*.31f,.391f,-.225f);
            if(id==0) shoulder=new(side*.49f,.438f,-.31f);
            if(id==1) shoulder=new(side*.224f,.722f,-.354f);
            if(id>=11) shoulder=new(side*.26f,.415f,-.32f);
            Transform palm=null;
            foreach(Transform part in driver)
            {
                if(side*part.localPosition.x<=0) continue;
                if(part.name=="Driver Arm")
                {
                    shoulder=part.localPosition;
                    palm=part.Find("Grip");
                }
                else if(part.name=="Hand" || part.name=="Sponge Hand" || part.name=="Star Hand") palm=part;
            }
            if(!palm) throw new System.InvalidOperationException("Missing grip for racer "+id);
            Vector3 reach=driver.InverseTransformPoint(palm.position)-shoulder;
            var joint=new GameObject("Wheel reach").transform;
            joint.SetParent(driver,false);
            joint.localPosition=shoulder;
            joint.localRotation=Quaternion.LookRotation(reach);
            for(int i=driver.childCount-1;i>=0;i--)
            {
                var p=driver.GetChild(i);
                if(side*p.localPosition.x>0 && (p.name.Contains("Arm") || p.name.Contains("Hand")))
                    p.SetParent(joint,true);
            }
            var grip=new GameObject("Palm anchor").transform;
            grip.SetParent(joint,false);
            grip.localPosition=Vector3.forward*reach.magnitude;
            var target=driver.InverseTransformPoint(wheel.TransformPoint(Vector3.right*(side*.25f)))-shoulder;
            joint.localRotation=Quaternion.FromToRotation(reach,target)*joint.localRotation;
            joint.localScale=new Vector3(1,1,target.magnitude/reach.magnitude);
        }
    }
}
