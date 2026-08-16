using UnityEngine;
using UnityEditor;
using System.IO;

public class SpriteAnimationBatchCreator
{
    [MenuItem("Tools/Create Animations From SpriteSheets")]
    static void CreateAnimationsFromSpriteSheets()
    {
        Object[] selection = Selection.objects;
        if (selection.Length == 0)
        {
            Debug.LogWarning("请先在 Project 中选中一些精灵图文件（Sprite Sheet）。");
            return;
        }

        foreach (Object obj in selection)
        {
            string spritePath = AssetDatabase.GetAssetPath(obj);
            // 加载该图集里的所有 Sprite
            Object[] sprites = AssetDatabase.LoadAllAssetsAtPath(spritePath);

            // 过滤出 Sprite 类型
            var spriteList = new System.Collections.Generic.List<Sprite>();
            foreach (var s in sprites)
            {
                if (s is Sprite) spriteList.Add(s as Sprite);
            }

            if (spriteList.Count == 0)
            {
                Debug.LogWarning("文件 " + spritePath + " 没有切割好的 Sprite。");
                continue;
            }

            // 创建动画剪辑
            AnimationClip clip = new AnimationClip();
            clip.frameRate = 30; // 默认帧率

            ObjectReferenceKeyframe[] keyFrames = new ObjectReferenceKeyframe[spriteList.Count];
            for (int i = 0; i < spriteList.Count; i++)
            {
                keyFrames[i] = new ObjectReferenceKeyframe
                {
                    time = i / clip.frameRate,
                    value = spriteList[i]
                };
            }

            EditorCurveBinding binding = new EditorCurveBinding
            {
                type = typeof(SpriteRenderer),
                path = "",
                propertyName = "m_Sprite"
            };

            AnimationUtility.SetObjectReferenceCurve(clip, binding, keyFrames);

            // 保存到同目录下
            string directory = Path.GetDirectoryName(spritePath);
            string fileName = obj.name + "_anim.anim";
            string animPath = Path.Combine(directory, fileName);

            AssetDatabase.CreateAsset(clip, animPath);
            AssetDatabase.SaveAssets();

            Debug.Log("动画已生成: " + animPath);
        }
    }
}
