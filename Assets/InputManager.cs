using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
    
public class InputManager : MonoBehaviour
{
    public InputDevice leftHandController;//左手柄的控制器

    private void Start()
    {
        leftHandController = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);//获得左手柄

    }
        private void Update()
    {
            Vector2 pos;//临时变量，用来存储左手柄的遥感的值；

            leftHandController.TryGetFeatureValue(CommonUsages.primary2DAxis, out pos);

            if (pos.y > 0)
            {
                //如果大于0代表遥感向上波动了
                transform.position += new Vector3(0, 0, 0.1f);//玩家向前移动
            }
            else
            {
                if (pos.y < 0)
                {
                    //代表遥感向下
                    transform.position -= new Vector3(0, 0, 0.1f);
                }
            }
    }
}
