using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public class ModelSwapWizard : ScriptableWizard
{
    public GameObject targetPrefab;
    public GameObject model;
    public string modelName = "Model";
    public string parentChild = "";
    public string keepChildren = "";
    public float targetHeight = 2f;
    public float baseLocalY = -1f;
    public float yRotation = 0f;
    public string animationKeyword = "Walk";

    [MenuItem("Tools/Art/Swap Model Into Prefab")]
    static void Open()
    {
        DisplayWizard<ModelSwapWizard>("Swap Model Into Prefab", "Swap");
    }

    static Transform FindDeep(Transform t, string n)
    {
        if (t.name == n) return t;
        foreach (Transform c in t)
        {
            var r = FindDeep(c, n);
            if (r != null) return r;
        }
        return null;
    }

    static void SetLayer(GameObject go, int layer)
    {
        go.layer = layer;
        foreach (Transform c in go.transform) SetLayer(c.gameObject, layer);
    }

    void OnWizardCreate()
    {
        if (targetPrefab == null || model == null)
        {
            EditorUtility.DisplayDialog("Swap Model", "Pick both a Target Prefab and a Model.", "OK");
            return;
        }

        string path = AssetDatabase.GetAssetPath(targetPrefab);
        var root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            Transform parent = root.transform;
            if (!string.IsNullOrEmpty(parentChild))
            {
                var p = FindDeep(root.transform, parentChild);
                if (p != null) parent = p;
            }

            var keep = new HashSet<string>(keepChildren.Split(',').Select(s => s.Trim()).Where(s => s.Length > 0));

            var children = new List<Transform>();
            foreach (Transform c in parent) children.Add(c);
            foreach (var c in children)
            {
                if (c.name == modelName || !keep.Contains(c.name))
                    DestroyImmediate(c.gameObject);
            }

            var inst = (GameObject)PrefabUtility.InstantiatePrefab(model, parent);
            PrefabUtility.UnpackPrefabInstance(inst, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            inst.name = modelName;
            foreach (var col in inst.GetComponentsInChildren<Collider>(true)) DestroyImmediate(col);

            inst.transform.localPosition = Vector3.zero;
            inst.transform.localRotation = Quaternion.Euler(0f, yRotation, 0f);
            inst.transform.localScale = Vector3.one;

            Bounds b = GetBounds(inst);
            float parentScaleY = Mathf.Max(0.0001f, parent.lossyScale.y);
            float currentLocalHeight = b.size.y / parentScaleY;
            if (currentLocalHeight > 0.0001f)
                inst.transform.localScale = Vector3.one * (targetHeight / currentLocalHeight);

            b = GetBounds(inst);
            Vector3 c0 = parent.InverseTransformPoint(new Vector3(b.center.x, b.min.y, b.center.z));
            inst.transform.localPosition = new Vector3(-c0.x, baseLocalY - c0.y, -c0.z);

            SetLayer(inst, root.layer);

            if (!string.IsNullOrEmpty(animationKeyword)) AddAnimation(inst);

            PrefabUtility.SaveAsPrefabAsset(root, path);
            Debug.Log("Swapped " + model.name + " into " + targetPrefab.name);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    static Bounds GetBounds(GameObject go)
    {
        var rends = go.GetComponentsInChildren<Renderer>(true);
        if (rends.Length == 0) return new Bounds(go.transform.position, Vector3.one);
        Bounds b = rends[0].bounds;
        foreach (var r in rends) b.Encapsulate(r.bounds);
        return b;
    }

    void AddAnimation(GameObject inst)
    {
        string modelPath = AssetDatabase.GetAssetPath(model);
        var clips = AssetDatabase.LoadAllAssetsAtPath(modelPath).OfType<AnimationClip>()
            .Where(c => !c.name.StartsWith("__preview__")).ToList();
        if (clips.Count == 0)
        {
            Debug.LogWarning("No animation clips found in " + model.name);
            return;
        }

        var clip = clips.FirstOrDefault(c => c.name.ToLower().Contains(animationKeyword.ToLower()));
        if (clip == null) clip = clips[0];

        var anim = inst.GetComponent<Animator>();
        if (anim == null) anim = inst.AddComponent<Animator>();

        Directory.CreateDirectory("Assets/Animations");
        string clean = model.name + "_" + clip.name;
        foreach (char ch in Path.GetInvalidFileNameChars()) clean = clean.Replace(ch, '_');
        string ctrlPath = AssetDatabase.GenerateUniqueAssetPath("Assets/Animations/" + clean + ".controller");

        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        var sm = ctrl.layers[0].stateMachine;
        var state = sm.AddState("Loop");
        state.motion = clip;
        sm.defaultState = state;

        anim.runtimeAnimatorController = ctrl;
        anim.applyRootMotion = false;
        anim.cullingMode = AnimatorCullingMode.CullUpdateTransforms;

        if (inst.GetComponent<ModelAnimLoop>() == null) inst.AddComponent<ModelAnimLoop>();
    }
}