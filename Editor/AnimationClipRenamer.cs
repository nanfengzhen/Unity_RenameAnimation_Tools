using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

// 这是一个编辑器扩展工具
public class AnimationClipRenamer : EditorWindow
{
    // 默认要删除的前缀（这就是你截图里那个超长的名字）
    private string prefixToRemove = "Avatar_Female_Size02_Belle_Ani_MainCity_";

    [MenuItem("Tools/动画片段批量重命名工具")]
    public static void ShowWindow()
    {
        GetWindow<AnimationClipRenamer>("动画重命名");
    }

    private void OnGUI()
    {
        GUILayout.Label("批量去除动画片段名称前缀", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        // 输入框，允许你修改要删除的前缀
        prefixToRemove = EditorGUILayout.TextField("要删除的前缀:", prefixToRemove);

        EditorGUILayout.Space();

        if (GUILayout.Button("开始重命名选中模型的动画"))
        {
            RenameSelectedModelAnimations();
        }

        EditorGUILayout.HelpBox("使用方法：\n1. 在 Project 窗口选中那个包含动画的 FBX 模型文件。\n2. 点击上面的按钮。\n3. 等待 Unity 重新导入完成。", MessageType.Info);
    }

    private void RenameSelectedModelAnimations()
    {
        // 获取所有选中的对象
        Object[] selectedObjects = Selection.objects;

        if (selectedObjects.Length == 0)
        {
            Debug.LogWarning("请先在 Project 窗口选中一个 FBX 模型！");
            return;
        }

        foreach (Object obj in selectedObjects)
        {
            string path = AssetDatabase.GetAssetPath(obj);

            // 获取该文件的模型导入器
            ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;

            if (importer == null)
            {
                Debug.LogWarning($"文件 {obj.name} 不是模型文件，跳过。");
                continue;
            }

            Debug.Log($"正在处理模型: {obj.name} ...");

            // 获取模型里定义的切片列表
            // 注意：clipAnimations 是这一份设置的副本，修改它需要重新赋值回去
            ModelImporterClipAnimation[] clips = importer.clipAnimations;

            // 如果 clips 为空，说明用户还没手动切分过，可能用的是 defaultClipAnimations
            // 但为了修改名字，我们需要把 default 转为 custom
            if (clips.Length == 0)
            {
                clips = importer.defaultClipAnimations;
            }

            bool changed = false;

            // 遍历修改名字
            for (int i = 0; i < clips.Length; i++)
            {
                string originalName = clips[i].name;

                if (originalName.Contains(prefixToRemove))
                {
                    // 替换名字
                    string newName = originalName.Replace(prefixToRemove, "");
                    clips[i].name = newName;
                    changed = true;
                    Debug.Log($"重命名: {originalName} -> {newName}");
                }
            }

            if (changed)
            {
                // 关键一步：把修改后的列表赋值回导入器
                importer.clipAnimations = clips;

                // 保存并强制重新导入（这步会让 Unity 读条）
                importer.SaveAndReimport();
                Debug.Log($"成功处理: {obj.name}");
            }
            else
            {
                Debug.Log($"模型 {obj.name} 中没有发现包含该前缀的动画片段。");
            }
        }
    }
}