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
namespace GeneXus.Programs.distributedcryptographylib {
   [Serializable]
   public class SdtRubyProcessor : GxUserType, IGxExternalObject
   {
      public SdtRubyProcessor( )
      {
         /* Constructor for serialization */
      }

      public SdtRubyProcessor( IGxContext context )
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

      public string finddevices( )
      {
         string returnfinddevices;
         if ( DistributedCryptographyLib_RubyProcessor_externalReference == null )
         {
            DistributedCryptographyLib_RubyProcessor_externalReference = new DistricutedCryptographyLib.RubyProcessor();
         }
         returnfinddevices = "";
         returnfinddevices = (string)(DistributedCryptographyLib_RubyProcessor_externalReference.FindDevices());
         return returnfinddevices ;
      }

      public string status( string gxTp_device )
      {
         string returnstatus;
         if ( DistributedCryptographyLib_RubyProcessor_externalReference == null )
         {
            DistributedCryptographyLib_RubyProcessor_externalReference = new DistricutedCryptographyLib.RubyProcessor();
         }
         returnstatus = "";
         returnstatus = (string)(DistributedCryptographyLib_RubyProcessor_externalReference.Status(gxTp_device));
         return returnstatus ;
      }

      public string logout( string gxTp_device )
      {
         string returnlogout;
         if ( DistributedCryptographyLib_RubyProcessor_externalReference == null )
         {
            DistributedCryptographyLib_RubyProcessor_externalReference = new DistricutedCryptographyLib.RubyProcessor();
         }
         returnlogout = "";
         returnlogout = (string)(DistributedCryptographyLib_RubyProcessor_externalReference.Logout(gxTp_device));
         return returnlogout ;
      }

      public string createoracle( )
      {
         string returncreateoracle;
         if ( DistributedCryptographyLib_RubyProcessor_externalReference == null )
         {
            DistributedCryptographyLib_RubyProcessor_externalReference = new DistricutedCryptographyLib.RubyProcessor();
         }
         returncreateoracle = "";
         returncreateoracle = (string)(DistributedCryptographyLib_RubyProcessor_externalReference.CreateOracle());
         return returncreateoracle ;
      }

      public string pair( string gxTp_device ,
                          string gxTp_oracleKey ,
                          string gxTp_encryptedOracle )
      {
         string returnpair;
         if ( DistributedCryptographyLib_RubyProcessor_externalReference == null )
         {
            DistributedCryptographyLib_RubyProcessor_externalReference = new DistricutedCryptographyLib.RubyProcessor();
         }
         returnpair = "";
         returnpair = (string)(DistributedCryptographyLib_RubyProcessor_externalReference.Pair(gxTp_device, gxTp_oracleKey, gxTp_encryptedOracle));
         return returnpair ;
      }

      public string unlock( string gxTp_device ,
                            string gxTp_networkType ,
                            string gxTp_oracleKey ,
                            string gxTp_encryptedOracle )
      {
         string returnunlock;
         if ( DistributedCryptographyLib_RubyProcessor_externalReference == null )
         {
            DistributedCryptographyLib_RubyProcessor_externalReference = new DistricutedCryptographyLib.RubyProcessor();
         }
         returnunlock = "";
         returnunlock = (string)(DistributedCryptographyLib_RubyProcessor_externalReference.Unlock(gxTp_device, gxTp_networkType, gxTp_oracleKey, gxTp_encryptedOracle));
         return returnunlock ;
      }

      public string getpublicinfo( string gxTp_device ,
                                   string gxTp_networkType ,
                                   string gxTp_walletType )
      {
         string returngetpublicinfo;
         if ( DistributedCryptographyLib_RubyProcessor_externalReference == null )
         {
            DistributedCryptographyLib_RubyProcessor_externalReference = new DistricutedCryptographyLib.RubyProcessor();
         }
         returngetpublicinfo = "";
         returngetpublicinfo = (string)(DistributedCryptographyLib_RubyProcessor_externalReference.GetPublicInfo(gxTp_device, gxTp_networkType, gxTp_walletType));
         return returngetpublicinfo ;
      }

      public string getutilitykeys( string gxTp_device ,
                                    string gxTp_networkType ,
                                    string gxTp_walletType )
      {
         string returngetutilitykeys;
         if ( DistributedCryptographyLib_RubyProcessor_externalReference == null )
         {
            DistributedCryptographyLib_RubyProcessor_externalReference = new DistricutedCryptographyLib.RubyProcessor();
         }
         returngetutilitykeys = "";
         returngetutilitykeys = (string)(DistributedCryptographyLib_RubyProcessor_externalReference.GetUtilityKeys(gxTp_device, gxTp_networkType, gxTp_walletType));
         return returngetutilitykeys ;
      }

      public string getchildmnemonic( string gxTp_device ,
                                      int gxTp_index )
      {
         string returngetchildmnemonic;
         if ( DistributedCryptographyLib_RubyProcessor_externalReference == null )
         {
            DistributedCryptographyLib_RubyProcessor_externalReference = new DistricutedCryptographyLib.RubyProcessor();
         }
         returngetchildmnemonic = "";
         returngetchildmnemonic = (string)(DistributedCryptographyLib_RubyProcessor_externalReference.GetChildMnemonic(gxTp_device, gxTp_index));
         return returngetchildmnemonic ;
      }

      public string seedsplit( string gxTp_device ,
                               string gxTp_mode ,
                               int gxTp_threshold ,
                               string gxTp_contactsJson )
      {
         string returnseedsplit;
         if ( DistributedCryptographyLib_RubyProcessor_externalReference == null )
         {
            DistributedCryptographyLib_RubyProcessor_externalReference = new DistricutedCryptographyLib.RubyProcessor();
         }
         returnseedsplit = "";
         returnseedsplit = (string)(DistributedCryptographyLib_RubyProcessor_externalReference.SeedSplit(gxTp_device, gxTp_mode, gxTp_threshold, gxTp_contactsJson));
         return returnseedsplit ;
      }

      public string seedfingerprint( string gxTp_seedHex )
      {
         string returnseedfingerprint;
         if ( DistributedCryptographyLib_RubyProcessor_externalReference == null )
         {
            DistributedCryptographyLib_RubyProcessor_externalReference = new DistricutedCryptographyLib.RubyProcessor();
         }
         returnseedfingerprint = "";
         returnseedfingerprint = (string)(DistributedCryptographyLib_RubyProcessor_externalReference.SeedFingerprint(gxTp_seedHex));
         return returnseedfingerprint ;
      }

      public string restoreseed( string gxTp_device ,
                                 string gxTp_seedHex )
      {
         string returnrestoreseed;
         if ( DistributedCryptographyLib_RubyProcessor_externalReference == null )
         {
            DistributedCryptographyLib_RubyProcessor_externalReference = new DistricutedCryptographyLib.RubyProcessor();
         }
         returnrestoreseed = "";
         returnrestoreseed = (string)(DistributedCryptographyLib_RubyProcessor_externalReference.RestoreSeed(gxTp_device, gxTp_seedHex));
         return returnrestoreseed ;
      }

      public string replacedevice( string gxTp_device ,
                                   string gxTp_networkType ,
                                   string gxTp_oracleKey ,
                                   string gxTp_encryptedOracle ,
                                   string gxTp_fingerprint )
      {
         string returnreplacedevice;
         if ( DistributedCryptographyLib_RubyProcessor_externalReference == null )
         {
            DistributedCryptographyLib_RubyProcessor_externalReference = new DistricutedCryptographyLib.RubyProcessor();
         }
         returnreplacedevice = "";
         returnreplacedevice = (string)(DistributedCryptographyLib_RubyProcessor_externalReference.ReplaceDevice(gxTp_device, gxTp_networkType, gxTp_oracleKey, gxTp_encryptedOracle, gxTp_fingerprint));
         return returnreplacedevice ;
      }

      public string hsmgenerations( string gxTp_device ,
                                    int gxTp_branch ,
                                    string gxTp_walletType )
      {
         string returnhsmgenerations;
         if ( DistributedCryptographyLib_RubyProcessor_externalReference == null )
         {
            DistributedCryptographyLib_RubyProcessor_externalReference = new DistricutedCryptographyLib.RubyProcessor();
         }
         returnhsmgenerations = "";
         returnhsmgenerations = (string)(DistributedCryptographyLib_RubyProcessor_externalReference.HsmGenerations(gxTp_device, gxTp_branch, gxTp_walletType));
         return returnhsmgenerations ;
      }

      public string hsmrotate( string gxTp_device ,
                               int gxTp_branch ,
                               string gxTp_walletType )
      {
         string returnhsmrotate;
         if ( DistributedCryptographyLib_RubyProcessor_externalReference == null )
         {
            DistributedCryptographyLib_RubyProcessor_externalReference = new DistricutedCryptographyLib.RubyProcessor();
         }
         returnhsmrotate = "";
         returnhsmrotate = (string)(DistributedCryptographyLib_RubyProcessor_externalReference.HsmRotate(gxTp_device, gxTp_branch, gxTp_walletType));
         return returnhsmrotate ;
      }

      public string hsmfinish( string gxTp_device ,
                               int gxTp_branch ,
                               int gxTp_generation ,
                               string gxTp_walletType )
      {
         string returnhsmfinish;
         if ( DistributedCryptographyLib_RubyProcessor_externalReference == null )
         {
            DistributedCryptographyLib_RubyProcessor_externalReference = new DistricutedCryptographyLib.RubyProcessor();
         }
         returnhsmfinish = "";
         returnhsmfinish = (string)(DistributedCryptographyLib_RubyProcessor_externalReference.HsmFinish(gxTp_device, gxTp_branch, gxTp_generation, gxTp_walletType));
         return returnhsmfinish ;
      }

      public string hsmsetgeneration( string gxTp_device ,
                                      int gxTp_branch ,
                                      int gxTp_current ,
                                      string gxTp_decryptOnly ,
                                      string gxTp_walletType )
      {
         string returnhsmsetgeneration;
         if ( DistributedCryptographyLib_RubyProcessor_externalReference == null )
         {
            DistributedCryptographyLib_RubyProcessor_externalReference = new DistricutedCryptographyLib.RubyProcessor();
         }
         returnhsmsetgeneration = "";
         returnhsmsetgeneration = (string)(DistributedCryptographyLib_RubyProcessor_externalReference.HsmSetGeneration(gxTp_device, gxTp_branch, gxTp_current, gxTp_decryptOnly, gxTp_walletType));
         return returnhsmsetgeneration ;
      }

      public string hsmgetpubkey( string gxTp_device ,
                                  string gxTp_networkType ,
                                  int gxTp_index ,
                                  int gxTp_generation ,
                                  string gxTp_walletType )
      {
         string returnhsmgetpubkey;
         if ( DistributedCryptographyLib_RubyProcessor_externalReference == null )
         {
            DistributedCryptographyLib_RubyProcessor_externalReference = new DistricutedCryptographyLib.RubyProcessor();
         }
         returnhsmgetpubkey = "";
         returnhsmgetpubkey = (string)(DistributedCryptographyLib_RubyProcessor_externalReference.HsmGetPubKey(gxTp_device, gxTp_networkType, gxTp_index, gxTp_generation, gxTp_walletType));
         return returnhsmgetpubkey ;
      }

      public string hsmenter( string gxTp_device ,
                              string gxTp_networkType ,
                              string gxTp_apiKey ,
                              string gxTp_walletType )
      {
         string returnhsmenter;
         if ( DistributedCryptographyLib_RubyProcessor_externalReference == null )
         {
            DistributedCryptographyLib_RubyProcessor_externalReference = new DistricutedCryptographyLib.RubyProcessor();
         }
         returnhsmenter = "";
         returnhsmenter = (string)(DistributedCryptographyLib_RubyProcessor_externalReference.HsmEnter(gxTp_device, gxTp_networkType, gxTp_apiKey, gxTp_walletType));
         return returnhsmenter ;
      }

      public string signtransaction( string gxTp_device ,
                                     string gxTp_networkType ,
                                     string gxTp_inputsJson ,
                                     string gxTp_sendTo ,
                                     string gxTp_amountBtc ,
                                     string gxTp_changeTo ,
                                     int gxTp_changeChain ,
                                     int gxTp_changeIndex ,
                                     string gxTp_feeBtc ,
                                     bool gxTp_sendAll )
      {
         string returnsigntransaction;
         if ( DistributedCryptographyLib_RubyProcessor_externalReference == null )
         {
            DistributedCryptographyLib_RubyProcessor_externalReference = new DistricutedCryptographyLib.RubyProcessor();
         }
         returnsigntransaction = "";
         returnsigntransaction = (string)(DistributedCryptographyLib_RubyProcessor_externalReference.SignTransaction(gxTp_device, gxTp_networkType, gxTp_inputsJson, gxTp_sendTo, gxTp_amountBtc, gxTp_changeTo, gxTp_changeChain, gxTp_changeIndex, gxTp_feeBtc, gxTp_sendAll));
         return returnsigntransaction ;
      }

      public string signtimebounty( string gxTp_device ,
                                    string gxTp_networkType ,
                                    string gxTp_txHex ,
                                    string gxTp_inputsJson )
      {
         string returnsigntimebounty;
         if ( DistributedCryptographyLib_RubyProcessor_externalReference == null )
         {
            DistributedCryptographyLib_RubyProcessor_externalReference = new DistricutedCryptographyLib.RubyProcessor();
         }
         returnsigntimebounty = "";
         returnsigntimebounty = (string)(DistributedCryptographyLib_RubyProcessor_externalReference.SignTimeBounty(gxTp_device, gxTp_networkType, gxTp_txHex, gxTp_inputsJson));
         return returnsigntimebounty ;
      }

      public Object ExternalInstance
      {
         get {
            if ( DistributedCryptographyLib_RubyProcessor_externalReference == null )
            {
               DistributedCryptographyLib_RubyProcessor_externalReference = new DistricutedCryptographyLib.RubyProcessor();
            }
            return DistributedCryptographyLib_RubyProcessor_externalReference ;
         }

         set {
            DistributedCryptographyLib_RubyProcessor_externalReference = (DistricutedCryptographyLib.RubyProcessor)(value);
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

      protected DistricutedCryptographyLib.RubyProcessor DistributedCryptographyLib_RubyProcessor_externalReference=null ;
   }

}
