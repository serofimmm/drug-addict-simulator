using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;
using System.Text.Json;
using Newtonsoft.Json;


public class initscript : MonoBehaviour
{
    void Start()
    {
        Application.runInBackground = true;
        string savePath = Application.persistentDataPath;
        var settings = new
        {
            name = "",
            showFps = false,
            showShadow = true,
        };
        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
        }
        if (!Directory.Exists(savePath + "/saves"))
        {
            Directory.CreateDirectory(savePath + "/saves");
        }
        if (!File.Exists(savePath + "/settings.json"))
        {
            File.WriteAllText(savePath + "/settings.json", JsonConvert.SerializeObject(settings));
        }
    }
    void Update()
    {
        
    }
}
