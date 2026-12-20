using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class startGame : MonoBehaviour
{
    public static string playerName;
    public static string gameIp;
    public static string worldName;
    GameObject buttons;
    private GameObject multiplayerDialog;

    void Start()
    {
        buttons = GameObject.Find("buttons");
        multiplayerDialog = GameObject.Find("multiplayerDialog");
    }

    void Update()
    {
        
    }

    public static void StartGame()
    {
       SceneManager.LoadScene("game");
        Debug.Log("Game started");
        startGame.playerName = GameObject.Find("name").transform.Find("Text Area").transform.Find("Text").GetComponent<TMP_Text>().text;
    }
    public void startMultiplayer()
    {
        GameObject.Find("buttons").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("buttons").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("multiplayerDialog").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("multiplayerDialog").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("buttons").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("loading").GetComponent<CanvasGroup>().alpha = 1;
        GameObject.Find("loading").GetComponent<CanvasGroup>().interactable = true;
        GameObject.Find("multiplayerDialog").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("setings").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("setings").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("setings").GetComponent<CanvasGroup>().blocksRaycasts = false;
        SceneManager.LoadScene("multiplayer");
        startGame.playerName = GameObject.Find("name").transform.Find("Text Area").transform.Find("Text").GetComponent<TMP_Text>().text;
        startGame.gameIp = GameObject.Find("multiplayerDialog").transform.Find("ip").transform.Find("Text Area").transform.Find("Text").GetComponent<TMP_Text>().text;
    }

    public void exitGame()
    {
        SceneManager.LoadScene("menu");
    }
    public void exitMultiplayer()
    {
        SceneManager.LoadScene("menu");
        multipayerMenu();
    }

    public void multipayerMenu()
    {
        GameObject.Find("multiplayerDialog").GetComponent<CanvasGroup>().alpha = 1;
        GameObject.Find("multiplayerDialog").GetComponent<CanvasGroup>().interactable = true;
        GameObject.Find("multiplayerDialog").GetComponent<CanvasGroup>().blocksRaycasts = true;
        GameObject.Find("buttons").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("buttons").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("buttons").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("loading").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("worlds menu").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("worlds menu").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("worlds menu").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("create world").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("create world").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("create world").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("setings").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("setings").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("setings").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("graphic setings").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("graphic setings").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("graphic setings").GetComponent<CanvasGroup>().blocksRaycasts = false;
    }
    public void backHome()
    {
        GameObject.Find("multiplayerDialog").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("multiplayerDialog").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("multiplayerDialog").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("Camera").transform.position = new Vector3(-6.81f, 2.81f, 9.38f);
        GameObject.Find("buttons").GetComponent<CanvasGroup>().alpha = 1;
        GameObject.Find("buttons").GetComponent<CanvasGroup>().interactable = true;
        GameObject.Find("buttons").GetComponent<CanvasGroup>().blocksRaycasts = true;
        GameObject.Find("loading").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("worlds menu").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("worlds menu").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("worlds menu").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("create world").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("create world").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("create world").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("setings").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("setings").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("setings").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("graphic setings").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("graphic setings").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("graphic setings").GetComponent<CanvasGroup>().blocksRaycasts = false;
    }

    public void worldsMenu()
    {
        GameObject.Find("multiplayerDialog").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("multiplayerDialog").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("multiplayerDialog").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("buttons").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("buttons").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("buttons").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("loading").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("worlds menu").GetComponent<CanvasGroup>().alpha = 1;
        GameObject.Find("worlds menu").GetComponent<CanvasGroup>().interactable = true;
        GameObject.Find("worlds menu").GetComponent<CanvasGroup>().blocksRaycasts = true;
        GameObject.Find("create world").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("create world").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("create world").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("setings").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("setings").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("setings").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("graphic setings").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("graphic setings").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("graphic setings").GetComponent<CanvasGroup>().blocksRaycasts = false;
        string savePath = Application.persistentDataPath + "/saves/";
        string[] dicts = Directory.GetDirectories(savePath);
        Debug.Log("там "+dicts.Length+" миров");
        int y = 200;
        foreach (string dict in dicts)
        {
            string d2 = dict;
            GameObject world = new GameObject(Path.GetFileName(d2));
            world.transform.SetParent(GameObject.Find("worlds menu").transform);
            RectTransform pos = world.AddComponent<RectTransform>();
            pos.anchoredPosition = new Vector2(-532, y);
            pos.sizeDelta = new Vector2(1000, 250);
            Image color = world.AddComponent<Image>();
            color.color = Color.gray;
            Button b = world.AddComponent<Button>();
            b.onClick.AddListener(() =>
            {
                worldName = Path.GetFileName(d2);
                startGame.StartGame();
            });
            GameObject text = new GameObject("Text (TMP)");
            text.transform.SetParent(b.transform, false);
            TextMeshProUGUI tmpText = text.AddComponent<TextMeshProUGUI>();
            tmpText.text = Path.GetFileName(d2);
            tmpText.fontSize = 70;
            tmpText.raycastTarget = false;
            y -= 220;
        }
    }

    public void createWorldMenu()
    {
        GameObject.Find("multiplayerDialog").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("multiplayerDialog").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("multiplayerDialog").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("buttons").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("buttons").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("buttons").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("loading").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("worlds menu").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("worlds menu").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("worlds menu").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("create world").GetComponent<CanvasGroup>().alpha = 1;
        GameObject.Find("create world").GetComponent<CanvasGroup>().interactable = true;
        GameObject.Find("create world").GetComponent<CanvasGroup>().blocksRaycasts = true;
        GameObject.Find("setings").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("setings").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("setings").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("graphic setings").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("graphic setings").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("graphic setings").GetComponent<CanvasGroup>().blocksRaycasts = false;
    }

    public void setingsMenu()
    {
        GameObject.Find("multiplayerDialog").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("multiplayerDialog").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("multiplayerDialog").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("buttons").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("buttons").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("buttons").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("loading").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("worlds menu").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("worlds menu").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("worlds menu").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("create world").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("create world").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("create world").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("setings").GetComponent<CanvasGroup>().alpha = 1;
        GameObject.Find("setings").GetComponent<CanvasGroup>().interactable = true;
        GameObject.Find("setings").GetComponent<CanvasGroup>().blocksRaycasts = true;
        GameObject.Find("graphic setings").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("graphic setings").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("graphic setings").GetComponent<CanvasGroup>().blocksRaycasts = false;
    }

    public void graphicsetingsMenu()
    {
        GameObject.Find("multiplayerDialog").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("multiplayerDialog").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("multiplayerDialog").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("buttons").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("buttons").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("buttons").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("loading").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("worlds menu").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("worlds menu").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("worlds menu").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("create world").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("create world").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("create world").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("setings").GetComponent<CanvasGroup>().alpha = 0;
        GameObject.Find("setings").GetComponent<CanvasGroup>().interactable = false;
        GameObject.Find("setings").GetComponent<CanvasGroup>().blocksRaycasts = false;
        GameObject.Find("graphic setings").GetComponent<CanvasGroup>().alpha = 1;
        GameObject.Find("graphic setings").GetComponent<CanvasGroup>().interactable = true;
        GameObject.Find("graphic setings").GetComponent<CanvasGroup>().blocksRaycasts = true;
        if (getsetings("showFps") == "False")
        {
            GameObject.Find("graphic setings").transform.Find("show fps").GetComponent<Button>().GetComponentInChildren<TMP_Text>().text = "hide fps";
        }
        else if (getsetings("showFps") == "True")
        {
            GameObject.Find("graphic setings").transform.Find("show fps").GetComponent<Button>().GetComponentInChildren<TMP_Text>().text = "show fps";
        }
        if (getsetings("showShadow") == "False")
        {
            GameObject.Find("graphic setings").transform.Find("show shadow").GetComponent<Button>().GetComponentInChildren<TMP_Text>().text = "hide shadow";
        }
        else if (getsetings("showShadow") == "True")
        {
            GameObject.Find("graphic setings").transform.Find("show shadow").GetComponent<Button>().GetComponentInChildren<TMP_Text>().text = "show shadow";
        }
    }

    public static void switchShowFps()
    {
        if(getsetings("showFps") == "True")
        {
            editSeting("showFps", "false");
            GameObject.Find("graphic setings").transform.Find("show fps").GetComponent<Button>().GetComponentInChildren<TMP_Text>().text = "hide fps";
        }
        else if(getsetings("showFps") == "False")
        {
            editSeting("showFps", "true");
            GameObject.Find("graphic setings").transform.Find("show fps").GetComponent<Button>().GetComponentInChildren<TMP_Text>().text = "show fps";
        }
    }

    public static void switchShowShadow()
    {
        if (getsetings("showShadow") == "True")
        {
            editSeting("showShadow", "false");
            GameObject.Find("graphic setings").transform.Find("show shadow").GetComponent<Button>().GetComponentInChildren<TMP_Text>().text = "hide shadow";
        }
        else if (getsetings("showShadow") == "False")
        {
            editSeting("showShadow", "true");
            GameObject.Find("graphic setings").transform.Find("show shadow").GetComponent<Button>().GetComponentInChildren<TMP_Text>().text = "show shadow";
        }
    }

    public void saveWorld()
    {
        string savePath = Application.persistentDataPath+"/saves/" + GameObject.Find("create world").transform.Find("name").GetComponent<TMP_InputField>().text;
        Directory.CreateDirectory(savePath);
        File.WriteAllText(savePath + "/world.json", "{}");
        startGame.worldName = GameObject.Find("create world").transform.Find("name").GetComponent<TMP_InputField>().text;
        Debug.Log("имя мира "+startGame.worldName);
        startGame.StartGame();
    }
    public void EnableConstraint()
    {
        transform.Find("Armature/Bone/Bone.001/Bone.002/Bone.064/hand").GetComponent<ParentConstraint>().constraintActive = true;
    }

    private static string getsetings(string key)
    {
        string savePath = Application.persistentDataPath;
        if (File.Exists(savePath + "/settings.json"))
        {
            string json = File.ReadAllText(savePath + "/settings.json");
            JsonDocument doc = JsonDocument.Parse(json);
            JsonElement root = doc.RootElement;
            JsonElement value = root.GetProperty(key);
            if (value.ValueKind == JsonValueKind.String)
            {
                return root.GetProperty(key).GetString();
            }
            else if(value.ValueKind == JsonValueKind.Number)
            {
                return root.GetProperty(key).GetInt32().ToString();
            }
            else if(value.ValueKind == JsonValueKind.True || value.ValueKind == JsonValueKind.False)
            {
                return root.GetProperty(key).GetBoolean().ToString();
            }
            
        }
        return null;
    }

    private static void editSeting(string key, string value)
    {
        string savePath = Application.persistentDataPath;
        if (File.Exists(savePath + "/settings.json"))
        {
            string json = File.ReadAllText(savePath + "/settings.json");
            JObject settings = JObject.Parse(json);
            settings[key] = JToken.Parse(value);
            File.WriteAllText(savePath + "/settings.json", JsonConvert.SerializeObject(settings));
        }
    }
}
