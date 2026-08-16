using UnityEngine;
using UnityEditor;
using System.IO;

public class SpriteAnimationCreator
{
    [MenuItem("Tools/Create Animation From Sprites")]
    static void CreateAnimationFromSprites()
    {
        Object[] selection = Selection.objects;
        if (selection.Length == 0)
        {
            Debug.LogWarning("请先在 Project 中选中一组 Sprite。");
            return;
        }

        // 获取第一个 Sprite 的路径和名字
        string spritePath = AssetDatabase.GetAssetPath(selection[0]);
        string directory = Path.GetDirectoryName(spritePath);
        string fileName = selection[0].name + ".anim";
        string animPath = Path.Combine(directory, fileName);

        // 创建动画剪辑
        AnimationClip clip = new AnimationClip();
        clip.frameRate = 30; // 默认帧率

        // 创建关键帧数组
        ObjectReferenceKeyframe[] keyFrames = new ObjectReferenceKeyframe[selection.Length];
        for (int i = 0; i < selection.Length; i++)
        {
            keyFrames[i] = new ObjectReferenceKeyframe
            {
                time = i / clip.frameRate,
                value = selection[i] as Sprite
            };
        }

        // 绑定到 SpriteRenderer 的 "m_Sprite" 属性
        EditorCurveBinding binding = new EditorCurveBinding
        {
            type = typeof(SpriteRenderer),
            path = "",
            propertyName = "m_Sprite"
        };

        AnimationUtility.SetObjectReferenceCurve(clip, binding, keyFrames);

        // 保存到精灵所在目录
        AssetDatabase.CreateAsset(clip, animPath);
        AssetDatabase.SaveAssets();

        Debug.Log("动画已生成: " + animPath);
    }
}