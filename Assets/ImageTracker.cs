using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using TMPro;

public class ImageTracker : MonoBehaviour
{
    private ARTrackedImageManager trackedImages;
    public GameObject[] ArPrefabs;
    public TMP_Text TextWidget;
    //public UIManager uiManager;

    List<GameObject> ARObjects = new List<GameObject>();

    // 在Inspector中，将场景里的那个“宿主”Canvas的Transform拖到这里
    public Transform parentCanvas;


    void Awake()
    {
        trackedImages = GetComponent<ARTrackedImageManager>();
        Debug.Log("游戏开始，Hello World!");
    }

    void OnEnable()
    {
        trackedImages.trackedImagesChanged += OnTrackedImagesChanged;
    }

    void OnDisable()
    {
        trackedImages.trackedImagesChanged -= OnTrackedImagesChanged;
    }


    // Event Handler
    private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
        //Create object based on image tracked
        foreach (var trackedImage in eventArgs.added)
        {
            foreach (var arPrefab in ArPrefabs)
            {
                if (trackedImage.referenceImage.name == arPrefab.name)
                {
                    // 第一种：世界空间锚定图片
                    var newPrefab = Instantiate(arPrefab, trackedImage.transform);

                    // 第二种：世界空间锚定相机
                    ////// 1. 实例化Prefab，初始位置可以先设为(0,0,0)
                    //var newPrefab = Instantiate(arPrefab);
                    ////// 2. 【核心】将预制件实例设置为Main Camera的子对象
                    //newPrefab.transform.SetParent(Camera.main.transform);
                    ////// 3. 设置UI在相机前方的“局部”位置和旋转
                    //////    - z轴设为distanceFromCamera，让它出现在镜头前
                    //////    - y轴设为heightOffset，可以微调高度
                    //newPrefab.transform.localPosition = new Vector3(0, -0.05f, 0.3f);
                    ////// 确保UI正对着你
                    //newPrefab.transform.localRotation = Quaternion.identity;

                    // 第三种：屏幕空间UI
                    //// 把UI预制件Panel放到MainUI画布
                    //var newPrefab = Instantiate(arPrefab, parentCanvas);


                    ARObjects.Add(newPrefab);
                }
            }
        }

        TextWidget.text = string.Empty;

        //Update tracking state
        foreach (var trackedImage in eventArgs.updated)
        {
            // 推荐方式：同时打印图片名和追踪状态
            //Debug.Log($"图片: {trackedImage.referenceImage.name} | 追踪状态: {trackedImage.trackingState}");
            TextWidget.text += $"图片: {trackedImage.referenceImage.name} | 追踪状态: {trackedImage.trackingState}\n";
            foreach (var gameObject in ARObjects)
            {
                if (gameObject.name.StartsWith(trackedImage.referenceImage.name))
                {
                    gameObject.SetActive(trackedImage.trackingState == TrackingState.Tracking);
                }
            }
        }

        //bool isAnyImageTracked = false;
        //foreach (var trackedImage in trackedImages.trackables)
        //{
        //    if (trackedImage.trackingState == UnityEngine.XR.ARSubsystems.TrackingState.Tracking)
        //    {
        //        isAnyImageTracked = true;
        //        break;
        //    }
        //}

        //// 【第3步】通过引用来调用UIManager的公共函数
        //if (uiManager != null) // 最好先检查一下引用是否为空，避免报错
        //{
        //    uiManager.ShowInfoPanel(isAnyImageTracked);
        //}

    }

    // Update is called once per frame
    void Update()
    {

    }
}