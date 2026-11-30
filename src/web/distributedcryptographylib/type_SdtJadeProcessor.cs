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
   public class SdtJadeProcessor : GxUserType, IGxExternalObject
   {
      public SdtJadeProcessor( )
      {
         /* Constructor for serialization */
      }

      public SdtJadeProcessor( IGxContext context )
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
         if ( DistributedCryptographyLib_JadeProcessor_externalReference == null )
         {
            DistributedCryptographyLib_JadeProcessor_externalReference = new DistricutedCryptographyLib.JadeProcessor();
         }
         returnfinddevices = "";
         returnfinddevices = (string)(DistributedCryptographyLib_JadeProcessor_externalReference.FindDevices());
         return returnfinddevices ;
      }

      public string findemulators( string gxTp_address )
      {
         string returnfindemulators;
         if ( DistributedCryptographyLib_JadeProcessor_externalReference == null )
         {
            DistributedCryptographyLib_JadeProcessor_externalReference = new DistricutedCryptographyLib.JadeProcessor();
         }
         returnfindemulators = "";
         returnfindemulators = (string)(DistributedCryptographyLib_JadeProcessor_externalReference.FindEmulators(gxTp_address));
         return returnfindemulators ;
      }

      public string status( string gxTp_device )
      {
         string returnstatus;
         if ( DistributedCryptographyLib_JadeProcessor_externalReference == null )
         {
            DistributedCryptographyLib_JadeProcessor_externalReference = new DistricutedCryptographyLib.JadeProcessor();
         }
         returnstatus = "";
         returnstatus = (string)(DistributedCryptographyLib_JadeProcessor_externalReference.Status(gxTp_device));
         return returnstatus ;
      }

      public string logout( string gxTp_device )
      {
         string returnlogout;
         if ( DistributedCryptographyLib_JadeProcessor_externalReference == null )
         {
            DistributedCryptographyLib_JadeProcessor_externalReference = new DistricutedCryptographyLib.JadeProcessor();
         }
         returnlogout = "";
         returnlogout = (string)(DistributedCryptographyLib_JadeProcessor_externalReference.Logout(gxTp_device));
         return returnlogout ;
      }

      public string pairwalletoracle( string gxTp_device ,
                                      string gxTp_oracleKey ,
                                      string gxTp_encryptedOracle )
      {
         string returnpairwalletoracle;
         if ( DistributedCryptographyLib_JadeProcessor_externalReference == null )
         {
            DistributedCryptographyLib_JadeProcessor_externalReference = new DistricutedCryptographyLib.JadeProcessor();
         }
         returnpairwalletoracle = "";
         returnpairwalletoracle = (string)(DistributedCryptographyLib_JadeProcessor_externalReference.PairWalletOracle(gxTp_device, gxTp_oracleKey, gxTp_encryptedOracle));
         return returnpairwalletoracle ;
      }

      public string unlock( string gxTp_device ,
                            string gxTp_networkType ,
                            string gxTp_oracleMode ,
                            string gxTp_oracleKey ,
                            string gxTp_encryptedOracle )
      {
         string returnunlock;
         if ( DistributedCryptographyLib_JadeProcessor_externalReference == null )
         {
            DistributedCryptographyLib_JadeProcessor_externalReference = new DistricutedCryptographyLib.JadeProcessor();
         }
         returnunlock = "";
         returnunlock = (string)(DistributedCryptographyLib_JadeProcessor_externalReference.Unlock(gxTp_device, gxTp_networkType, gxTp_oracleMode, gxTp_oracleKey, gxTp_encryptedOracle));
         return returnunlock ;
      }

      public string getpublicinfo( string gxTp_device ,
                                   string gxTp_networkType ,
                                   string gxTp_walletType )
      {
         string returngetpublicinfo;
         if ( DistributedCryptographyLib_JadeProcessor_externalReference == null )
         {
            DistributedCryptographyLib_JadeProcessor_externalReference = new DistricutedCryptographyLib.JadeProcessor();
         }
         returngetpublicinfo = "";
         returngetpublicinfo = (string)(DistributedCryptographyLib_JadeProcessor_externalReference.GetPublicInfo(gxTp_device, gxTp_networkType, gxTp_walletType));
         return returngetpublicinfo ;
      }

      public string getutilitywords( string gxTp_device )
      {
         string returngetutilitywords;
         if ( DistributedCryptographyLib_JadeProcessor_externalReference == null )
         {
            DistributedCryptographyLib_JadeProcessor_externalReference = new DistricutedCryptographyLib.JadeProcessor();
         }
         returngetutilitywords = "";
         returngetutilitywords = (string)(DistributedCryptographyLib_JadeProcessor_externalReference.GetUtilityWords(gxTp_device));
         return returngetutilitywords ;
      }

      public string utilitykeys( string gxTp_utilityWords ,
                                 string gxTp_networkType ,
                                 string gxTp_walletType )
      {
         string returnutilitykeys;
         if ( DistributedCryptographyLib_JadeProcessor_externalReference == null )
         {
            DistributedCryptographyLib_JadeProcessor_externalReference = new DistricutedCryptographyLib.JadeProcessor();
         }
         returnutilitykeys = "";
         returnutilitykeys = (string)(DistributedCryptographyLib_JadeProcessor_externalReference.UtilityKeys(gxTp_utilityWords, gxTp_networkType, gxTp_walletType));
         return returnutilitykeys ;
      }

      public string showaddress( string gxTp_device ,
                                 string gxTp_networkType ,
                                 string gxTp_walletType ,
                                 int gxTp_chain ,
                                 int gxTp_index )
      {
         string returnshowaddress;
         if ( DistributedCryptographyLib_JadeProcessor_externalReference == null )
         {
            DistributedCryptographyLib_JadeProcessor_externalReference = new DistricutedCryptographyLib.JadeProcessor();
         }
         returnshowaddress = "";
         returnshowaddress = (string)(DistributedCryptographyLib_JadeProcessor_externalReference.ShowAddress(gxTp_device, gxTp_networkType, gxTp_walletType, gxTp_chain, gxTp_index));
         return returnshowaddress ;
      }

      public Object ExternalInstance
      {
         get {
            if ( DistributedCryptographyLib_JadeProcessor_externalReference == null )
            {
               DistributedCryptographyLib_JadeProcessor_externalReference = new DistricutedCryptographyLib.JadeProcessor();
            }
            return DistributedCryptographyLib_JadeProcessor_externalReference ;
         }

         set {
            DistributedCryptographyLib_JadeProcessor_externalReference = (DistricutedCryptographyLib.JadeProcessor)(value);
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

      protected DistricutedCryptographyLib.JadeProcessor DistributedCryptographyLib_JadeProcessor_externalReference=null ;
   }

}
