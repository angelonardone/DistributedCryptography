using System;
using System.Collections;
using GeneXus.Utils;
using GeneXus.Resources;
using GeneXus.Application;
using GeneXus.Metadata;
using GeneXus.Cryptography;
using GeneXus.Encryption;
using GeneXus.Http.Client;
using System.Reflection;
using System.Xml.Serialization;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
namespace GeneXus.Programs.hsm {
   [Serializable]
   public class SdtHsmManager : GxUserType, IGxExternalObject
   {
      public SdtHsmManager( )
      {
         /* Constructor for serialization */
      }

      public SdtHsmManager( IGxContext context )
      {
         this.context = context;
         initialize();
      }

      private static Hashtable mapper;
      public override string JsonMap( string value )
      {
         if ( mapper == null )
         {
            mapper = new Hashtable();
         }
         return (string)mapper[value]; ;
      }

      public string newapikey( )
      {
         string returnnewapikey;
         returnnewapikey = "";
         returnnewapikey = (string)(DistricutedCryptographyLib.DistricutedCryptographyLib.HsmManager.NewApiKey());
         return returnnewapikey ;
      }

      public bool initialize( string gxTp_hsmRootExtPrivKey ,
                              string gxTp_networkType ,
                              int gxTp_currentGeneration ,
                              string gxTp_decryptOnlyGenerations ,
                              string gxTp_apiKey ,
                              bool gxTp_requireHmac )
      {
         bool returninitialize;
         returninitialize = false;
         returninitialize = (bool)(DistricutedCryptographyLib.DistricutedCryptographyLib.HsmManager.Initialize(gxTp_hsmRootExtPrivKey, gxTp_networkType, gxTp_currentGeneration, gxTp_decryptOnlyGenerations, gxTp_apiKey, gxTp_requireHmac));
         return returninitialize ;
      }

      public bool setaccess( string gxTp_apiKey ,
                             bool gxTp_requireHmac )
      {
         bool returnsetaccess;
         returnsetaccess = false;
         returnsetaccess = (bool)(DistricutedCryptographyLib.DistricutedCryptographyLib.HsmManager.SetAccess(gxTp_apiKey, gxTp_requireHmac));
         return returnsetaccess ;
      }

      public bool isactive( )
      {
         bool returnisactive;
         returnisactive = false;
         returnisactive = (bool)(DistricutedCryptographyLib.DistricutedCryptographyLib.HsmManager.IsActive());
         return returnisactive ;
      }

      public bool isonruby( )
      {
         bool returnisonruby;
         returnisonruby = false;
         returnisonruby = (bool)(DistricutedCryptographyLib.DistricutedCryptographyLib.HsmManager.IsOnRuby());
         return returnisonruby ;
      }

      public string getrubydevice( )
      {
         string returngetrubydevice;
         returngetrubydevice = "";
         returngetrubydevice = (string)(DistricutedCryptographyLib.DistricutedCryptographyLib.HsmManager.GetRubyDevice());
         return returngetrubydevice ;
      }

      public bool isrunningwithapikey( string gxTp_apiKey )
      {
         bool returnisrunningwithapikey;
         returnisrunningwithapikey = false;
         returnisrunningwithapikey = (bool)(DistricutedCryptographyLib.DistricutedCryptographyLib.HsmManager.IsRunningWithApiKey(gxTp_apiKey));
         return returnisrunningwithapikey ;
      }

      public string getpublickey( string gxTp_credentials ,
                                  int gxTp_index )
      {
         string returngetpublickey;
         returngetpublickey = "";
         returngetpublickey = (string)(DistricutedCryptographyLib.DistricutedCryptographyLib.HsmManager.GetPublicKey(gxTp_credentials, gxTp_index));
         return returngetpublickey ;
      }

      public string sign( string gxTp_credentials ,
                          string gxTp_message ,
                          int gxTp_index )
      {
         string returnsign;
         returnsign = "";
         returnsign = (string)(DistricutedCryptographyLib.DistricutedCryptographyLib.HsmManager.Sign(gxTp_credentials, gxTp_message, gxTp_index));
         return returnsign ;
      }

      public string signschnorr( string gxTp_credentials ,
                                 string gxTp_message ,
                                 int gxTp_index )
      {
         string returnsignschnorr;
         returnsignschnorr = "";
         returnsignschnorr = (string)(DistricutedCryptographyLib.DistricutedCryptographyLib.HsmManager.SignSchnorr(gxTp_credentials, gxTp_message, gxTp_index));
         return returnsignschnorr ;
      }

      public string encrypttopubkey( string gxTp_credentials ,
                                     string gxTp_message ,
                                     string gxTp_recipientPubKey )
      {
         string returnencrypttopubkey;
         returnencrypttopubkey = "";
         returnencrypttopubkey = (string)(DistricutedCryptographyLib.DistricutedCryptographyLib.HsmManager.EncryptToPubKey(gxTp_credentials, gxTp_message, gxTp_recipientPubKey));
         return returnencrypttopubkey ;
      }

      public string encrypt( string gxTp_credentials ,
                             string gxTp_message ,
                             int gxTp_index )
      {
         string returnencrypt;
         returnencrypt = "";
         returnencrypt = (string)(DistricutedCryptographyLib.DistricutedCryptographyLib.HsmManager.Encrypt(gxTp_credentials, gxTp_message, gxTp_index));
         return returnencrypt ;
      }

      public string decrypt( string gxTp_credentials ,
                             string gxTp_cipher ,
                             int gxTp_index )
      {
         string returndecrypt;
         returndecrypt = "";
         returndecrypt = (string)(DistricutedCryptographyLib.DistricutedCryptographyLib.HsmManager.Decrypt(gxTp_credentials, gxTp_cipher, gxTp_index));
         return returndecrypt ;
      }

      public int getcurrentgeneration( )
      {
         int returngetcurrentgeneration;
         returngetcurrentgeneration = 0;
         returngetcurrentgeneration = (int)(DistricutedCryptographyLib.DistricutedCryptographyLib.HsmManager.GetCurrentGeneration());
         return returngetcurrentgeneration ;
      }

      public string getloadedgenerations( )
      {
         string returngetloadedgenerations;
         returngetloadedgenerations = "";
         returngetloadedgenerations = (string)(DistricutedCryptographyLib.DistricutedCryptographyLib.HsmManager.GetLoadedGenerations());
         return returngetloadedgenerations ;
      }

      public bool finishgeneration( int gxTp_generation )
      {
         bool returnfinishgeneration;
         returnfinishgeneration = false;
         returnfinishgeneration = (bool)(DistricutedCryptographyLib.DistricutedCryptographyLib.HsmManager.FinishGeneration(gxTp_generation));
         return returnfinishgeneration ;
      }

      public int findgeneration( string gxTp_hsmRootExtPrivKey ,
                                 string gxTp_networkType ,
                                 int gxTp_index ,
                                 string gxTp_pubKey ,
                                 int gxTp_maxGeneration )
      {
         int returnfindgeneration;
         returnfindgeneration = 0;
         returnfindgeneration = (int)(DistricutedCryptographyLib.DistricutedCryptographyLib.HsmManager.FindGeneration(gxTp_hsmRootExtPrivKey, gxTp_networkType, gxTp_index, gxTp_pubKey, gxTp_maxGeneration));
         return returnfindgeneration ;
      }

      public int getlastgeneration( )
      {
         int returngetlastgeneration;
         returngetlastgeneration = 0;
         returngetlastgeneration = (int)(DistricutedCryptographyLib.DistricutedCryptographyLib.HsmManager.GetLastGeneration());
         return returngetlastgeneration ;
      }

      public string getpublickeyofgeneration( string gxTp_credentials ,
                                              int gxTp_index ,
                                              int gxTp_generation )
      {
         string returngetpublickeyofgeneration;
         returngetpublickeyofgeneration = "";
         returngetpublickeyofgeneration = (string)(DistricutedCryptographyLib.DistricutedCryptographyLib.HsmManager.GetPublicKeyOfGeneration(gxTp_credentials, gxTp_index, gxTp_generation));
         return returngetpublickeyofgeneration ;
      }

      public string reencrypt( string gxTp_credentials ,
                               string gxTp_cipher ,
                               int gxTp_index )
      {
         string returnreencrypt;
         returnreencrypt = "";
         returnreencrypt = (string)(DistricutedCryptographyLib.DistricutedCryptographyLib.HsmManager.Reencrypt(gxTp_credentials, gxTp_cipher, gxTp_index));
         return returnreencrypt ;
      }

      public void clear( )
      {
         DistricutedCryptographyLib.DistricutedCryptographyLib.HsmManager.Clear() ;
         return  ;
      }

      public string getlasterror( )
      {
         string returngetlasterror;
         returngetlasterror = "";
         returngetlasterror = (string)(DistricutedCryptographyLib.DistricutedCryptographyLib.HsmManager.GetLastError());
         return returngetlasterror ;
      }

      public Object ExternalInstance
      {
         get {
            return null ;
         }

         set {
         }

      }

      [XmlIgnore]
      private static GXTypeInfo _typeProps;
      protected override GXTypeInfo TypeInfo
      {
         get {
            return _typeProps ;
         }

         set {
            _typeProps = value ;
         }

      }

      public void initialize( )
      {
         return  ;
      }

   }

}
