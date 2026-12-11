---
title: What our servers can see
description: What stays on your computer, what goes through the Distributed Cryptography servers, and what we can and cannot read.
---

The application runs on your computer. Our servers are only used by the [online features](/online/), and they
are designed to hold as little as possible.

## Local (offline)

These never leave your computer:

- Your words, your password and your seed.
- Your bitcoin keys.
- Your encrypted notes, files, passwords and authenticator backups.
- Your chat history.
- The names you give your contacts. They are not sent in groups either: the other members see only the
  beginning of a user name, or their own name for their own contacts.

They are stored in your wallet folder, encrypted. See [How your data is protected](/security/).

The bitcoin wallet connects to the Bitcoin network to read balances and send payments. The offline tools need
no connection at all.

## Server (online)

When you [log in anonymously](/online/), this is what exists on our side.

| What | Can we read it? |
|---|---|
| Your **user name** and the public key behind it | Yes. It is a key of your wallet made only for logging in. It is not your name or your e-mail, and it is not one of your bitcoin addresses. |
| Your **contacts** | No. The list is encrypted on your computer before it is sent, with a new key every time it changes. |
| Your **groups**: who is in them, their shares, their settings | No. Each group is encrypted with a key that only its members have. |
| **Messages** between users (invitations, group messages, signatures) | No. Each one is encrypted for the person who must read it. Messages are deleted once they have been delivered. |
| **Chat** | No. It travels over Nostr relays, encrypted for your contact. |
| **Files** you encrypt for other users | We never receive them. You send the encrypted file yourself, any way you like. |
| Your **bitcoin addresses** | Balances are read from an Electrum server. As with any light wallet, the server that answers sees which addresses are asked about. They are not part of your user account. You can [use your own Electrum server](/wallet/servers/). |

### What the server does know

To be clear about the limits:

- It knows that a user name exists, and when it connects.
- It knows that encrypted blobs belong to a user name, and their size.
- To deliver a message it has to know which user name the message is for. And because you send it while you
  are logged in, it knows who sends it, at the moment it is sent. It cannot read what the message says.
- Like any internet service, it sees the network address (IP) a connection comes from. Use a VPN or Tor if that
  matters to you.

### The connections are not encrypted by default

What you send is encrypted on your computer before it leaves: messages, contacts, groups, chat and signatures
travel as ciphertext, and logging in is a signature, not a password. **The connections themselves are not
encrypted by default**:

| Connection | Default |
|---|---|
| Electrum server | TCP without TLS, port 50100 |
| Login server | http, port 80 |
| Nostr relays (chat) | `ws://`, port 4848 |

Someone who watches your network (your internet provider, someone on the same Wi-Fi) cannot read your
messages or take your bitcoin, but **can see which bitcoin addresses your wallet asks the Electrum server
about** (and so your balance and payments), and when and how much you talk to the login server and the relays.

To close that:

- Use a server with TLS: in [Config](/wallet/servers/) tick **Secure (TLS)** for the Electrum server and
  **Secure (https)** for the login server, with the port that server uses for TLS; for the relays, use
  [Configure your Nostr servers](/online/#your-own-nostr-servers-optional) on the *User Info* page.
- Or [run your own Electrum server](/wallet/servers/) next to your own bitcoin node.
- Or connect through a VPN or Tor.

Encrypted connections by default are planned.

### No account, no personal data

There is no registration form. We do not ask for a name, an e-mail or a phone number, so we have none to lose,
sell or hand over.

## If our servers disappeared

- Your **bitcoin** is not affected. Your wallet is standard (BIP 39 and BIP 84; BIP 86 for a wallet created before
  the next release) and can be restored with your words and your password (only the words for a Ruby, Trezor or
  Jade wallet), in this application or in other software that supports those standards.
- Your **offline tools** keep working.
- The online features (contacts, chat, Smart Groups) need the servers.
