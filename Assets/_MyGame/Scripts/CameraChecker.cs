using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraChecker : MonoBehaviour
{
    private enum Mode//Enum型(列挙型)名前の付いた定数の集まり。複数の条件で処理を行いたいときに使う。(従来はint等の真偽だが、3つ以上の条件分岐を付けたい時に)
    {
        None,
        Render,
        RenderOut,
    }

    private Mode _mode;

    // Start is called before the first frame update
    void Start()
    {
        _mode = Mode.None;
    }

    // Update is called once per frame
    void Update()
    {
        _Dead();
    }

    private void OnWillRenderObject()//Renderコンポーネント(Unity内のSprite Renderer等のコンポーネント)が入っているオブジェクトがカメラに映った時に呼ばれるメソッド
    {
        if (Camera.current.name == "Main Camera")//カメラ外でも、Sceneビューに映っていると消えないので、Main Cameraに映っているかどうかを判定する。
        {
            _mode = Mode.Render;
        }
    }

    private void _Dead()
    {
        if(_mode == Mode.RenderOut)
        {
            Destroy(gameObject);
        }

        if(_mode == Mode.Render)
        {
            _mode = Mode.RenderOut;
        }
    }
}
